import Ossia 1.0 as Ossia

// Read-only Google Calendar for ossia score (requires Ossia.OAuth).
// 1. Enable the Calendar API and create a Desktop OAuth client in Google Cloud.
// 2. Set /settings/calendar_id (Calendar settings > Integrate calendar > Calendar ID,
//    or "primary"). Set /commands/client_id and /commands/client_secret, then
//    trigger /commands/auth. Alternatively send an access token to /commands/token.
// 3. Map /current/progress, /next/countdown, /events/started or /channels/... .
// Times are in seconds. All-day events use the calendar's zone. No calendar writes.
// The first snapshot sets levels without firing impulses. Later added/removed
// impulses describe changes within the overlapping, filtered observation window.

Ossia.Mapper
{
  // Customize before loading the device. All conditions on a channel must match.
  // Use unique, address-safe names. Patterns are JavaScript regular expressions.
  property var channels: [
    { name: "Opening", title: "Opening" },
    { name: "Performance", pattern: "^(Concert|Performance)" },
    { name: "Studio", location: "Studio A" },
    { name: "Lighting", color: 5 }
  ]

  // Optional /current/parameters: put JSON (e.g. {"preset":3,"intensity":0.7})
  // or one key: value per line in the event description. Only these keys are read.
  property var parameters: [
    { name: "preset", type: Ossia.Type.Int, value: 0 },
    { name: "intensity", type: Ossia.Type.Float, value: 1.0 },
    { name: "scene", type: Ossia.Type.String, value: "" }
  ]

  property string calendarId: ""
  property string filter: ""
  property int refreshInterval: 60
  property int lookahead: 86400
  property bool enabled: true
  property bool authorized: false
  property bool connected: false
  property double refreshAt: 0
  property var request: null
  property var snapshot: null
  property var selection: null
  property var published: ({})

  property var auth: Ossia.OAuth {
    id: oauth
    authorizationUrl: "https://accounts.google.com/o/oauth2/v2/auth"
    accessTokenUrl: "https://oauth2.googleapis.com/token"
    requestedScopeTokens: [ "https://www.googleapis.com/auth/calendar.events.readonly" ]
    onTokenChanged: function(token) {
      authorized = token !== "";
      publish("/status/authorized", authorized);
      reset();
    }
    onRequestFailed: function(error) { fail("OAuth: " + error); }
  }

  // Don't retrigger score mappings on every clock tick for unchanged values.
  function publish(path, value) {
    var last = published[path];
    if (last === value) return;
    if (Array.isArray(value) && last && last.length === value.length
        && value.every(function(v, i) { return v === last[i]; })) return;
    published[path] = value;
    Device.write(path, value);
  }

  function fail(message) {
    request = null;
    connected = false;
    publish("/status/error", message);
    refreshAt = Date.now() + refreshInterval * 1000;
    // Keep evaluating the last complete snapshot during network outages.
  }

  function reset() {
    request = null;
    snapshot = null;
    selection = null;
    connected = false;
    refreshAt = 0;
    publish("/status/calendar_name", "");
    publish("/status/last_refresh", "");
    publish("/status/error", "");
    eventInfo(null);
    evaluate(Date.now(), true);
    selection = null; // Next successful fetch is a new baseline.
  }

  function refresh(now) {
    if (!enabled || !authorized || !calendarId || request) return;
    var from = Math.floor(now / 1000) * 1000;
    var until = from + lookahead * 1000;
    var url = "https://www.googleapis.com/calendar/v3/calendars/"
            + encodeURIComponent(calendarId) + "/events?singleEvents=true&orderBy=startTime"
            + "&timeMin=" + encodeURIComponent(new Date(from).toISOString())
            + "&timeMax=" + encodeURIComponent(new Date(until).toISOString())
            + "&fields=nextPageToken,summary,timeZone,items(id,etag,summary,description,location,colorId,start,end,status)";
    if (filter) url += "&q=" + encodeURIComponent(filter);

    var batch = { from: from, until: until, events: [], byId: Object.create(null) };
    request = batch;
    function page(token) {
      batch.deadline = Date.now() + 60000;
      var pageUrl = url + (token ? "&pageToken=" + encodeURIComponent(token) : "");
      oauth.send("GET", pageUrl, {}, function(response, error) {
        if (request !== batch) return; // Disabled, reconfigured or timed out.
        if (error) {
          var reason = error;
          try { reason = JSON.parse(error.body).error || error; } catch (_) {}
          if (reason.code === 401) {
            authorized = false;
            publish("/status/authorized", false);
          }
          fail(reason.message || "Calendar request failed");
          return;
        }
        // A partial response may omit an empty items array.
        if (response && response.timeZone && response.items === undefined) response.items = [];
        if (!response || !Array.isArray(response.items)) {
          fail("Invalid Calendar response");
          return;
        }
        for (var item of response.items) {
          if (item.status === "cancelled" || !item.id || batch.byId[item.id]) continue;
          var start = timestamp(item.start, response.timeZone);
          var end = timestamp(item.end, response.timeZone);
          if (!(end > start)) continue;
          var event = { item: item, start: start, end: end };
          batch.events.push(event);
          batch.byId[item.id] = event;
        }
        if (response.nextPageToken) {
          page(response.nextPageToken);
          return;
        }
        // Never publish partial pages or infer deletions from a failed request.
        batch.events.sort(function(a, b) { return a.start - b.start; });
        var previous = snapshot;
        snapshot = batch;
        request = null;
        connected = true;
        var fetched = Date.now();
        refreshAt = fetched + refreshInterval * 1000;
        publish("/status/error", "");
        publish("/status/calendar_name", response.summary || "");
        publish("/status/last_refresh", new Date(fetched).toISOString());
        evaluate(fetched, true);
        if (previous) changes(previous, batch);
      });
    }
    page("");
  }

  function timestamp(field, zone) {
    if (!field) return NaN;
    if (field.dateTime) return Date.parse(field.dateTime);
    // Google's exclusive end.date is already midnight on the following day.
    return Date.fromLocaleString(Qt.locale("C"), field.date + " " + zone, "yyyy-MM-dd tttt").getTime();
  }

  function eventInfo(item) {
    publish("/events/id", item ? item.id : "");
    publish("/events/title", item && item.summary || "");
    publish("/events/description", item && item.description || "");
    publish("/events/json", item ? JSON.stringify(item) : "");
  }

  function notify(kind, event) {
    eventInfo(event.item);
    Device.write("/events/" + kind, true);
  }

  function changes(before, after) {
    for (var event of after.events) {
      var old = before.byId[event.item.id];
      if (old) {
        if (old.item.etag !== event.item.etag) notify("changed", event);
      } else if (event.start < before.until && event.end > before.from) {
        notify("added", event);
      }
    }
    for (var old of before.events) {
      if (!after.byId[old.item.id] && old.end > after.from && old.start < after.until)
        notify("removed", old);
    }
  }

  function matches(rule, item) {
    return (rule.title === undefined || rule.title === item.summary)
        && (!rule.regex || rule.regex.test(item.summary || ""))
        && (rule.location === undefined || rule.location === item.location)
        && (rule.color === undefined || rule.color === Number(item.colorId || 0));
  }

  function select(events, now, rule) {
    var active = [];
    var next = null;
    for (var event of events) {
      if (event.end <= now || (rule && !matches(rule, event.item))) continue;
      if (event.start > now) {
        next = event;
        break;
      }
      active.push(event);
    }
    // Events are sorted: prefer the most recently started during overlaps.
    return { active: active, current: active[active.length - 1], next: next };
  }

  function metadata(prefix, event) {
    var item = event ? event.item : {};
    publish(prefix + "id", item.id || "");
    publish(prefix + "title", item.summary || "");
    publish(prefix + "description", item.description || "");
    publish(prefix + "location", item.location || "");
    publish(prefix + "color", Number(item.colorId || 0));
    publish(prefix + "allday", !!(item.start && item.start.date));
    publish(prefix + "start", item.start ? item.start.dateTime || item.start.date : "");
    publish(prefix + "end", item.end ? item.end.dateTime || item.end.date : "");
    publish(prefix + "duration", event ? (event.end - event.start) / 1000 : 0);
  }

  function readParameters(description) {
    var values = Object.create(null);
    try {
      var data = JSON.parse(description);
      if (data && typeof data === "object" && !Array.isArray(data)) values = data;
    } catch (_) {
      for (var line of description.split(/\r?\n|<br\s*\/?>/i)) {
        var colon = line.indexOf(":");
        if (colon > 0) values[line.slice(0, colon).trim()] = line.slice(colon + 1).trim();
      }
    }
    for (var param of parameters) {
      var v = values[param.name];
      if (param.type === Ossia.Type.Int || param.type === Ossia.Type.Float) {
        if (typeof v === "string" && v.trim()) v = Number(v);
        if (typeof v !== "number" || !isFinite(v) || (param.type === Ossia.Type.Int && !Number.isInteger(v)))
          v = param.value;
      } else if (param.type === Ossia.Type.Bool) {
        if (v === "true" || v === "false") v = v === "true";
        if (typeof v !== "boolean") v = param.value;
      } else if (typeof v !== "string") v = param.value;
      publish("/current/parameters/" + param.name, v);
    }
  }

  function agenda(events, active, now) {
    var items = events.filter(function(e) { return e.end > now; });
    function title(e) { return e.item.summary || ""; }
    publish("/agenda/count", items.length);
    publish("/agenda/titles", items.map(title));
    publish("/agenda/active", active.map(title));
    publish("/agenda/upcoming", items.slice(active.length).map(title));
    publish("/agenda/json", JSON.stringify(items.map(function(e) { return e.item; })));
  }

  function timing(path, state, now) {
    var event = state.current;
    publish(path + "progress", event ? (now - event.start) / (event.end - event.start) : 0);
    publish(path + "remaining", event ? (event.end - now) / 1000 : 0);
    publish(path === "/current/" ? "/next/countdown" : path + "countdown",
            state.next ? (state.next.start - now) / 1000 : -1);
  }

  function transitions(before, after, kind) {
    for (var event of before) {
      if (!after.some(function(e) { return e.item.id === event.item.id; })) {
        notify(kind, event);
        for (var rule of channels) {
          if (matches(rule, event.item)) Device.write("/channels/" + rule.name + "/" + kind, true);
        }
      }
    }
  }

  function evaluate(now, force) {
    var old = selection;
    var changed = force || !old || now < old.time || now >= old.boundary;
    if (changed) {
      var events = snapshot ? snapshot.events : [];
      selection = select(events, now, null);
      selection.boundary = selection.next ? selection.next.start : Infinity;
      for (var event of selection.active)
        selection.boundary = Math.min(selection.boundary, event.end);
      selection.channels = channels.map(function(rule) { return select(events, now, rule); });
      metadata("/current/", selection.current);
      metadata("/next/", selection.next);
      readParameters(selection.current && selection.current.item.description || "");
      agenda(events, selection.active, now);
      publish("/current/count", selection.active.length);
      publish("/current/active", !!selection.current);
      publish("/next/available", !!selection.next);
    }
    selection.time = now;
    timing("/current/", selection, now);
    publish("/current/elapsed", selection.current ? (now - selection.current.start) / 1000 : 0);
    for (var i = 0; i < channels.length; ++i) {
      var path = "/channels/" + channels[i].name + "/";
      var state = selection.channels[i];
      if (changed) {
        publish(path + "description", state.current && state.current.item.description || "");
        publish(path + "active", !!state.current);
      }
      timing(path, state, now);
    }
    if (changed && old) {
      transitions(old.active, selection.active, "ended");
      transitions(selection.active, old.active, "started");
    }
  }

  // Mapper polls one node locally; HTTP requests run asynchronously and much less often.
  function tick() {
    var now = Date.now();
    if (request && now >= request.deadline) fail("Calendar request timed out");
    if (now >= refreshAt) refresh(now);
    if (snapshot) evaluate(now, false);
    return connected;
  }

  function createTree() {
    var T = Ossia.Type;
    function group(name, children) { return { name: name, children: children }; }
    function output(name, type, value) {
      return { name: name, type: type, access: Ossia.Access.Get, value: value };
    }
    function input(name, type, value, description, set) {
      return { name: name, type: type, value: value, description: description,
               access: Ossia.Access.Set, write: function(v) { set(Device.toValue(v)); } };
    }
    function timingNodes() {
      return [output("active", T.Bool), output("remaining", T.Float),
              { name: "progress", type: T.Float, access: Ossia.Access.Get, min: 0, max: 1 }];
    }
    function fields() {
      return [output("id", T.String), output("title", T.String), output("description", T.String),
              output("location", T.String), output("color", T.Int), output("allday", T.Bool),
              output("start", T.String), output("end", T.String), output("duration", T.Float)];
    }
    var channelNodes = channels.map(function(rule) {
      if (rule.pattern) rule.regex = new RegExp(rule.pattern);
      return group(rule.name, timingNodes().concat([
        output("description", T.String), output("countdown", T.Float, -1),
        output("started", T.Impulse), output("ended", T.Impulse)
      ]));
    });
    var parameterNodes = parameters.map(function(p) { return output(p.name, p.type, p.value); });
    return [
      group("commands", [
        input("client_id", T.String, "", "Desktop OAuth client ID", function(v) { oauth.clientIdentifier = v; }),
        input("client_secret", T.String, "", "OAuth client secret", function(v) { oauth.clientIdentifierSharedKey = v; }),
        input("token", T.String, "", "Use an existing OAuth access token", function(v) { oauth.accessToken = v; }),
        input("auth", T.Impulse, undefined, "Authorize read-only calendar access", function() {
          if (!oauth.clientIdentifier) { fail("Set /commands/client_id before authorizing"); return; }
          oauth.grant();
        }),
        input("refresh", T.Impulse, undefined, "Refresh events now", function() {
          if (!calendarId) { fail("Set /settings/calendar_id first"); return; }
          if (!authorized) { fail("Authorize with /commands/auth or /commands/token"); return; }
          refresh(Date.now());
        })
      ]),
      group("settings", [
        input("calendar_id", T.String, calendarId, "Calendar ID or primary", function(v) {
          if (v.trim() !== calendarId) { calendarId = v.trim(); reset(); }
        }),
        input("filter", T.String, filter, "Google Calendar free-text search", function(v) {
          if (v !== filter) { filter = v; reset(); }
        }),
        input("refresh_interval", T.Int, refreshInterval, "Seconds between requests (minimum 5)", function(v) {
          refreshInterval = Math.max(5, v);
          refreshAt = Date.now() + refreshInterval * 1000;
        }),
        input("lookahead", T.Int, lookahead, "Seconds to look ahead (minimum 1)", function(v) {
          if (v !== lookahead) { lookahead = Math.max(1, v); reset(); }
        }),
        input("enabled", T.Bool, enabled, "Enable polling and event feedback", function(v) {
          if (v !== enabled) { enabled = v; reset(); }
        })
      ]),
      group("status", [
        output("authorized", T.Bool), output("error", T.String), output("last_refresh", T.String),
        output("calendar_name", T.String),
        { name: "connected", type: T.Bool, access: Ossia.Access.Get, interval: 100, read: tick }
      ]),
      group("current", fields().concat(timingNodes(), [
        output("count", T.Int), output("elapsed", T.Float), group("parameters", parameterNodes)
      ])),
      group("next", fields().concat([output("available", T.Bool), output("countdown", T.Float, -1)])),
      group("events", [
        output("started", T.Impulse), output("ended", T.Impulse), output("changed", T.Impulse),
        output("added", T.Impulse), output("removed", T.Impulse), output("id", T.String),
        output("title", T.String), output("description", T.String), output("json", T.String)
      ]),
      group("agenda", [
        output("count", T.Int), output("titles", T.List), output("active", T.List),
        output("upcoming", T.List), output("json", T.String, "[]")
      ]),
      group("channels", channelNodes)
    ];
  }
}
