# Changelog

## 0.2.3 - 9 November 2026

- The window minimizes to the tray. Minimize takes it off the task bar entirely and
  leaves the app in the notification area's hidden-icon overflow; click the icon to bring
  the window back, or use Show Trim Zero / Quit in its menu. Closing the window still
  quits.
- Start with Windows no longer leaves a taskbar button. A minimized window still held a
  slot in the task bar for the whole session, so the auto-start now hides the window
  instead: no window on the desktop and no button. It keeps running, keeps talking to the
  sim and keeps the ZERO hotkey.
- The single-instance restore finds a hidden window, not only a visible one.

## 0.2.2 - 27 October 2026

- ZERO records a takeoff datum only on the ground. Pressed in flight it re-datums the
  wheel and leaves the takeoff band and the saved mark alone; before this, an autopilot
  leg followed by a ZERO replaced both with wherever the autopilot had left you.
- The gain for each side of the datum follows the axis direction, so an inverted wheel
  uses the gain for the end it's turning toward. It was using the other one, about a
  third out.
- The direction switch no longer reports its change under the wrong name, so it can't
  show NORMAL while the app runs INVERTED.
- Trim speed is 0.6 / 0.8 / 1.0. The old 1.6 reached the trim limit two thirds of the
  way round the wheel and left the rest dead; a saved value above 1.0 is clamped on
  load.
- A travel SET pressed at the wrong end now says so instead of failing quietly.
- Tooltips draw on a dark surface. They were white text on the system's light popup.
- Esc closes the settings panel. Magenta Debrief maker's mark in About.
- README footer with the Magenta lockup in light and dark variants; the Magenta marks
  are recorded as trademarks, not MIT.

## 0.2.1 - 19 October 2026

- Device auto-detect now only picks a device whose name contains "Trim". A Meza
  Switch Panel or a joystick no longer wins by containing "Meza". Devices with no axes
  are rejected, so a button-only panel cannot be read as a constant 0. Changing the
  device or axis clears the saved takeoff datum, because the mark is a count on that
  axis.
- A new aircraft no longer says WHEEL OFF DATUM before the first ZERO. Drift, the
  wheel figure and the ghost tick stay hidden until a takeoff datum exists; the status
  reads READY and the dial prompts PRESS ZERO AT THE MARK.
- Start with Windows (minimized) setting. It waits for MSFS; no service, no admin, no
  tray. A second launch restores the running window instead of only showing a message.

## 0.2.0 - 19 October 2026

- Device picker for any DirectInput analogue wheel, not only the Meza. A device named
  Meza or Trim is auto-detected; anything else is selected under DEVICE in settings.
- Tip jar link in the settings footer, next to the version. It opens
  https://magentadebrief.com/donate/ in the default browser.
- Direction and the takeoff datum are remembered per aircraft. Switching to a known
  aircraft restores its datum; the aircraft's live trim is still the control base, so
  the first wheel movement cannot snap.
- The version in the settings footer and the feedback subject comes from the build.

## 0.1.0 - 18 October 2026

First public build.

- One 400 x 632 window: trim dial, ZERO, NORMAL/INVERTED direction switch, minimize,
  feedback link.
- Reads one DirectInput axis at about 250 Hz off the UI thread; writes elevator trim at
  50 Hz.
- Writes `ELEVATOR TRIM POSITION` relative to the sim's live value. Never writes the
  wheel's absolute angle.
- ZERO records the wheel count and aircraft trim; it does not move the aircraft.
- Two gains either side of the mark, from a measured two-point calibration.
- Drift between the aircraft and the wheel datum, shown on the dial and in the meters.
- Autopilot clutch: wheel held while `AUTOPILOT MASTER` is on; reseeds on disconnect.
- Direction remembered per aircraft; window position remembered; always-on-top setting.
- Per-user settings at `%LOCALAPPDATA%\TrimZero\settings.json`; no network, no telemetry,
  no updater.
- Fixed per-side gains and the first-run `PRESS ZERO AT THE MARK` prompt.
