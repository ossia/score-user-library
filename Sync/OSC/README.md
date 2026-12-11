# OSC command namespaces

How score writes and reads cues and the transport over OSC, one namespace per
file. A device's Sync tab lists them in its OSC commands row.

- `message`: `play`, `stop`, `pause`, `resume`, `locate`, `cue.go`, `cue.stop`,
  `cue.load`
- `address`: sent and received; `send`: only sent; `receive`: only received
- `{cue}` and `{list}` in the address are the cue's number and list
- `value`: `{cue}` (the cue number is the value) or `{smpte}` (a locate's
  timecode); nothing for an impulse

A message is read by the first command whose address matches, and sent by the
first command it gives every part to.
