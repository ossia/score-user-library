// SPDX-License-Identifier: MIT
import QtQuick
import QtQuick.Window
import QtQuick.Controls as C
import QtQuick.Layouts
import Score as S

S.ScriptUI {
    id: root
    objectName: "pixliteShowtimePanel"
    implicitWidth: 540
    implicitHeight: 630
    property var controller: null
    property string attachedName: ""
    readonly property var client: controller ? controller.showtime : null
    readonly property bool readyForCommand: !!client && client.ready && !client.busy
    readonly property bool canPlayShow: readyForCommand && client.catalogueFresh
    readonly property bool canControlPlayback: readyForCommand && client.canControlPlayback
    readonly property bool canNavigatePlaylist: readyForCommand && client.canNavigatePlaylist
    readonly property var hostWindow: Window.window
    // Busy and delivery notifications can share the same status snapshot.
    readonly property string statusText: client ? client.statusJson : "{}"
    readonly property var reportedStatus: JSON.parse(statusText)
    readonly property bool paused: !!reportedStatus.state && reportedStatus.state.paus === true
    readonly property bool connected: !!client && client.ready
    readonly property bool showSettings: !connected || settings.checked
    onConnectedChanged: {
        // Another panel or Device Explorer can change the shared session.
        if (password) password.clear()
        if (settings) settings.checked = false
        if (diagnostics) diagnostics.checked = false
    }
    onVisibleChanged: { if (!visible && password) password.clear() }
    Connections {
        target: root.controller
        function onEndpointChanged() { password.clear() }
    }
    Connections {
        target: root.hostWindow
        function onVisibleChanged() {
            if ((!root.hostWindow || !root.hostWindow.visible) && password)
                password.clear()
        }
    }

    function displayName(file) {
        return file.replace(/\.(scn|pl)$/i, "")
    }
    function controllerError() {
        if (!client || !client.ready)
            return ""
        var state = reportedStatus.state || {}
        if (!Object.prototype.hasOwnProperty.call(state, "err"))
            return ""
        var error = state.err
        var message = "Controller reported an error"
        if (error && typeof error === "object") {
            if (typeof error.code === "number" && Number.isInteger(error.code)
                    && error.code >= 1 && error.code <= 4294967295)
                message += " (" + error.code + ")"
            if (typeof error.msg === "string") {
                var detail = error.msg.replace(/[\u0000-\u001f\u007f]/g, " ").trim().slice(0, 240)
                if (detail.length > 0)
                    message += ": " + detail
            }
        }
        return message
    }
    function nowPlaying() {
        if (!client || !client.ready)
            return "Controller state unavailable"
        if (controllerError().length > 0)
            return reportedStatus.mode === "playback" ? "Playback impaired" : "Controller state impaired"
        var params = reportedStatus.params || {}
        var state = reportedStatus.state || {}
        if (reportedStatus.mode === "playback") {
            var name = params.op === "File" && typeof params.file === "string" ? displayName(params.file) :
                typeof params.op === "string" ? params.op : "Playback"
            return "Now playing: " + name + (state.paus === true ? " (paused)" : "")
        }
        return "Reported mode: " + client.mode
    }

    function attach() {
        attachedName = deviceName.text
        var candidate = S.Editor.device(deviceName.text)
        controller = candidate && candidate.showtime ? candidate : null
        password.clear()
    }
    function currentItem() {
        if (!client || !client.canNavigatePlaylist)
            return ""
        var state = reportedStatus.state || {}
        if (typeof state.op !== "string")
            return "Current playlist item not yet reported"
        var description = state.op === "File" && typeof state.file === "string" ? displayName(state.file) : state.op
        return "Current item: " + description + (typeof state.item === "number" ? " (position " + state.item + ")" : "")
    }
    function rememberDevice() {
        beginUpdateState("Choose PixLite device")
        updateState("deviceName", deviceName.text)
        endUpdateState()
        attach()
    }
    function connectController() {
        if (!controller || !client || client.busy)
            return
        controller.connectSession(password.text)
        password.clear()
    }
    function playShow(selector) {
        if (!canPlayShow || !selector.typedName.length)
            return
        // Preparing a show can synchronously remove or replace the device.
        var target = controller
        selector.prepare()
        if (target && controller === target && client)
            target.trigger(selector.playlist ? "/shows/play_playlist" : "/shows/play_scene")
    }
    loadState: function(state) {
        deviceName.text = state && typeof state.deviceName === "string" ? state.deviceName : "PixLite"
        attach()
    }
    stateUpdated: function(key, value) {
        if (key === "deviceName") {
            deviceName.text = typeof value === "string" ? value : "PixLite"
            attach()
        }
    }

    Timer {
        interval: 500
        repeat: true
        running: root.visible && (!root.hostWindow || root.hostWindow.visible) && root.attachedName.length > 0
        triggeredOnStart: true
        onTriggered: {
            // Resolve only a local score object. Rebuilding or removing a device
            // must not retain its old client, connect it or send a network request.
            var candidate = S.Editor.device(root.attachedName)
            var next = candidate && candidate.showtime ? candidate : null
            if (root.controller !== next) {
                password.clear()
                root.controller = next
            }
        }
    }
    Rectangle { anchors.fill: parent; color: viewport.palette.window }
    C.ScrollView {
        id: viewport
        anchors.fill: parent
        contentWidth: availableWidth
        ColumnLayout {
            width: parent.width
            spacing: 10
            C.Label { text: "PixLite SHOWTime"; font.pixelSize: 22; Layout.topMargin: 12; Layout.leftMargin: 12 }
            ColumnLayout {
                Layout.fillWidth: true
                Layout.leftMargin: 12
                Layout.rightMargin: 12
                spacing: 10
                C.Label {
                    Layout.fillWidth: true
                    textFormat: Text.PlainText
                    text: root.controller ? (root.connected ? root.attachedName + "  " : "") + root.controller.endpoint :
                          "Add a PixLite Mk3 in Device Explorer. If it is missing, check that your score build includes SHOWTime."
                    wrapMode: Text.Wrap
                }
                C.Label { text: "Device Explorer name"; visible: root.showSettings }
                RowLayout {
                    Layout.fillWidth: true
                    visible: root.showSettings
                    C.TextField {
                        id: deviceName
                        objectName: "pixliteDeviceName"
                        text: "PixLite"
                        placeholderText: "PixLite"
                        Accessible.name: "Device Explorer name"
                        Layout.fillWidth: true
                        onTextEdited: {
                            root.attachedName = ""
                            root.controller = null
                            password.clear()
                        }
                        onAccepted: root.rememberDevice()
                    }
                    C.Button {
                        text: "Use device"
                        enabled: deviceName.text.length > 0 && (!root.controller || deviceName.text !== root.attachedName)
                        onClicked: root.rememberDevice()
                    }
                }
                C.TextField {
                    id: password
                    visible: !root.connected
                    objectName: "pixlitePassword"
                    Layout.fillWidth: true
                    echoMode: TextInput.Password
                    placeholderText: "Operator password, if required"
                    Accessible.name: "Operator password"
                    enabled: !!root.controller && !!root.client && !root.client.busy
                    onAccepted: root.connectController()
                }
                RowLayout {
                    Layout.fillWidth: true
                    C.Button {
                        id: connectButton
                        visible: !root.connected
                        objectName: "pixliteConnect"
                        text: "Connect"
                        enabled: !!root.controller && !!root.client && !root.client.busy
                        onClicked: root.connectController()
                    }
                    C.Button {
                        id: settings
                        objectName: "pixliteSettings"
                        visible: root.connected
                        checkable: true
                        text: "Settings"
                    }
                    C.Button {
                        visible: root.connected || (!!root.client && root.client.busy)
                        text: root.connected ? "Disconnect" : "Cancel"
                        enabled: !!root.client
                        onClicked: { root.client.disconnectFrom(); password.clear() }
                    }
                }
                C.Label {
                    objectName: "pixlitePhase"
                    textFormat: Text.PlainText
                    text: root.client ? root.client.phase : "No PixLite device attached"
                    font.bold: true
                }
                C.Label {
                    objectName: "pixliteError"
                    textFormat: Text.PlainText
                    text: root.client ? root.client.error : ""
                    visible: text.length > 0
                    wrapMode: Text.Wrap
                    Layout.fillWidth: true
                }
                C.Label {
                    objectName: "pixliteControllerError"
                    textFormat: Text.PlainText
                    text: root.controllerError()
                    visible: text.length > 0
                    wrapMode: Text.Wrap
                    Layout.fillWidth: true
                }
                C.Label {
                    textFormat: Text.PlainText
                    text: root.nowPlaying()
                    font.bold: true
                    font.pixelSize: 17
                    wrapMode: Text.Wrap
                    Layout.fillWidth: true
                }
                C.Label {
                    textFormat: Text.PlainText
                    text: root.currentItem()
                    visible: text.length > 0
                    wrapMode: Text.Wrap
                    Layout.fillWidth: true
                }
                RowLayout {
                    visible: !!root.client && root.client.canControlPlayback
                    C.Button {
                        objectName: "pixlitePause"
                        text: "Pause"
                        enabled: root.canControlPlayback && !root.paused
                        onClicked: root.controller.trigger("/playback/pause")
                    }
                    C.Button {
                        objectName: "pixliteResume"
                        text: "Resume"
                        enabled: root.canControlPlayback && root.paused
                        onClicked: root.controller.trigger("/playback/resume")
                    }
                }
                GridLayout {
                    visible: !!root.client && root.client.canNavigatePlaylist
                    Layout.fillWidth: true
                    columns: width >= 330 ? 3 : 1
                    C.Button {
                        objectName: "pixlitePrevious"
                        Layout.fillWidth: true
                        text: "Previous item"
                        enabled: root.canNavigatePlaylist
                        onClicked: root.controller.trigger("/playback/previous_item")
                    }
                    C.Button {
                        objectName: "pixliteRestart"
                        Layout.fillWidth: true
                        text: "Restart item"
                        enabled: root.canNavigatePlaylist
                        onClicked: root.controller.trigger("/playback/restart_item")
                    }
                    C.Button {
                        objectName: "pixliteNext"
                        Layout.fillWidth: true
                        text: "Next item"
                        enabled: root.canNavigatePlaylist
                        onClicked: root.controller.trigger("/playback/next_item")
                    }
                }
                RowLayout {
                    C.Button { text: "Refresh status"; enabled: root.readyForCommand; onClicked: root.controller.trigger("/state/refresh") }
                    C.Button { text: "Refresh shows"; enabled: root.readyForCommand; onClicked: root.controller.trigger("/media/refresh") }
                }
                C.Label { text: "Scenes"; font.bold: true }
                ShowSelector {
                    id: scenes
                    objectName: "pixliteSceneSelector"
                    Layout.fillWidth: true
                    client: root.client
                    playlist: false
                    playbackEnabled: root.canPlayShow
                    onPlayRequested: root.playShow(scenes)
                }
                C.Label { text: "Playlists"; font.bold: true }
                ShowSelector {
                    id: playlists
                    objectName: "pixlitePlaylistSelector"
                    Layout.fillWidth: true
                    client: root.client
                    playlist: true
                    playbackEnabled: root.canPlayShow
                    onPlayRequested: root.playShow(playlists)
                }
                C.Label {
                    text: "Names are case sensitive. Only Play starts playback."
                    wrapMode: Text.Wrap
                    Layout.fillWidth: true
                }
                C.Label { text: "Output mode"; font.bold: true }
                GridLayout {
                    Layout.fillWidth: true
                    columns: width >= 330 ? 3 : 1
                    C.Button {
                        objectName: "pixliteLive"
                        Layout.fillWidth: true
                        text: "Live"
                        enabled: root.readyForCommand
                        onClicked: root.controller.trigger("/mode/live")
                        C.ToolTip.visible: hovered
                        C.ToolTip.text: "Use the controller's configured live input."
                    }
                    C.Button {
                        objectName: "pixliteBlank"
                        Layout.fillWidth: true
                        text: "Blank"
                        enabled: root.readyForCommand
                        onClicked: root.controller.trigger("/mode/blank")
                        C.ToolTip.visible: hovered
                        C.ToolTip.text: "Blank the outputs until another mode is selected."
                    }
                    C.Button {
                        objectName: "pixliteFreeze"
                        Layout.fillWidth: true
                        text: "Freeze"
                        enabled: root.readyForCommand
                        onClicked: root.controller.trigger("/mode/freeze")
                        C.ToolTip.visible: hovered
                        C.ToolTip.text: "Hold the current output until another mode is selected."
                    }
                }
                C.Label {
                    objectName: "pixliteLastCommand"
                    textFormat: Text.PlainText
                    text: root.client && root.client.commandAction.length > 0 ? "Last command: " + root.client.commandAction + (root.client.commandFile.length > 0 ? " " + root.displayName(root.client.commandFile) : "") + " (" + root.client.delivery + ")" : "No command sent"
                    wrapMode: Text.Wrap
                    Layout.fillWidth: true
                }
                C.Button {
                    id: diagnostics
                    objectName: "pixliteDiagnostics"
                    visible: !!root.client && root.client.statisticsSupported === true
                    checkable: true
                    text: checked ? "Hide diagnostics" : "Show diagnostics"
                }
                C.Button {
                    objectName: "pixliteReadStats"
                    text: "Read CPU statistics"
                    visible: diagnostics.visible && diagnostics.checked
                    enabled: visible && root.readyForCommand
                    onClicked: root.client.refreshStatistics()
                }
                C.Label {
                    objectName: "pixliteCpuStats"
                    readonly property var stats: root.client ? root.client.deviceStats : null
                    function reading(key, unit) {
                        return stats && typeof stats[key] === "number" ? stats[key] + unit : "Unavailable"
                    }
                    visible: diagnostics.visible && diagnostics.checked
                    text: "CPU temperature: " + reading("current", " \u00b0C")
                        + " (min " + reading("min", " \u00b0C") + ", max " + reading("max", " \u00b0C") + ")"
                        + "\nCPU utilisation: " + reading("cpu", "%")
                    textFormat: Text.PlainText
                    wrapMode: Text.Wrap
                    Layout.fillWidth: true
                }
            }
            Item { Layout.preferredHeight: 12 }
        }
    }
}
