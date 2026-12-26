# PixLite SHOWTime

Trigger scenes and playlists stored on a PixLite Mk3. Use a trusted lighting
network. The controller uses unencrypted HTTP.

1. Look for **Advatek PixLite Mk3 (SHOWTime)** in Device Explorer. This preset
   needs a build with that device. The library alone cannot add it. Remove
   the standalone PixLite addon before using a build with native support.
2. Open `PixLite SHOWTime.score` with its `qml` folder alongside it. Edit
   **PixLite** in Device Explorer and choose a controller on your subnet.
3. Select **PixLite SHOWTime** on the timeline and click **Show/hide UI** in
   the Inspector. Check the address and connect.
4. Keep the timeline stopped. Choose a show and click **Play scene** or
   **Play playlist**. **Live** returns the outputs to the configured input.

Before running the timeline, replace the two example filenames in the Play
states. Later cues still run if a file is missing. Stopping score leaves
the controller running. Projects reopen disconnected.

To use just the panel, load `qml/Showtime.qml` and enter the Device Explorer
name under **Settings** if you have renamed the device.

The example and this guide use the library's CC BY-SA 4.0 licence.
The QML code is [MIT licensed](qml/LICENSE).
