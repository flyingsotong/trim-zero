# Trim Zero

**Make the TAKE OFF mark mean something.**

Analogue trim wheel calibration for Microsoft Flight Simulator. Free, Windows 10/11,
no telemetry, no updater.

[Download the latest release](https://github.com/flyingsotong/trim-zero/releases/latest)  ·  [Flightsim.to](https://flightsim.to/addon/123726/trim-zero)  ·  [Source](https://github.com/flyingsotong/trim-zero)  ·  [Tip jar](https://magentadebrief.com/donate/) if it earns its place

> v0.2.3, November 2026: starting with Windows no longer leaves a taskbar button. It runs
> out of sight, ZERO still works from the hotkey, and launching it again brings the window
> back. All of v0.2.2 is in this build.

![Trim Zero](docs/og.png)

## The problem

An analogue trim wheel is an absolute axis. The sim's autopilot, a reload, or a lost
control preset moves trim; the wheel does not. The next movement snaps the aircraft to
the wheel, and the physical TAKE OFF mark stops matching the aircraft.

SimTrim solved the snap by writing trim relative to the sim's live value. Trim Zero
adds the missing half: a datum for the physical mark, calibration for the wheel's short
arc, and a visible drift when the aircraft and the box disagree.

## What it does

- **Zero.** Records the wheel count at the TAKE OFF mark and the aircraft's trim. It
  writes no trim, so it cannot move the aircraft.
- **Two gains**, one either side of the mark. At FAST (1.0) the top stop reaches full
  nose-up and the bottom stop reaches full nose-down, whatever the wheel's geometry;
  NORMAL (0.8) and SLOW (0.6) trade a bit of single-sweep range for finer control.
- **Drift.** Shows when the autopilot or anything else has moved the trim away from the
  mark, and by how much.
- **Direction switch.** Normal or inverted, one tap, remembered per aircraft.
- **Per-aircraft datum.** Direction and the takeoff datum are remembered for each
  aircraft; switching back restores them without moving the aircraft.
- **Autopilot clutch.** The wheel is inert while the autopilot is flying; on disconnect
  the control reseeds but the datum is kept, so the mark does not silently lie.
- **Start with Windows.** Optional; starts out of sight, with no window and no taskbar
  button, and waits for MSFS. No service, no admin.
- **Tray icon.** Minimize takes the window off the task bar and leaves it in the tray's
  hidden-icon overflow. Click it to bring the window back, or use Show / Quit in its
  menu. Closing the window still quits.
- **Trim bar output (in development).** Settings can drive a DIY 10-segment USB LED bar
  that shows the aircraft's trim, autopilot included, with an amber takeoff band. The
  bar hardware is not built yet; the output is off by default.
- One 400 x 632 window. No updater, no telemetry, no network.

## Screenshots

![Before and after](docs/before-after.png)

![Main screen](docs/zeroed.png)

![Settings](docs/settings.png)

## Supported wheels

Any manual trim wheel that appears as a DirectInput axis. The Meza Trim is the tested
device; Trim Zero lists every attached game controller under **DEVICE**, so Saitek /
Logitech, Desktop Pilot and DIY wheels can be selected too. It does not assume the wheel
is a Meza.

Not supported: encoder wheels such as the Honeycomb Bravo or Sierra. They send button
steps, not an axis.

## The trim bar

A vertical 10-LED position indicator in the Ray Allen RP4 spirit, driven by Trim Zero
over USB serial. Green fill is the aircraft's trim over its full travel; the amber
segment is the takeoff datum for the loaded aircraft; the end segment turns red at a
travel limit. When the sim is not running the bar goes dark rather than showing a stale
guess. Because it reads the aircraft and not the wheel, the autopilot can never make it
lie. Settings: **INDICATOR** picks the bar's COM port (OFF by default), **BRIGHTNESS**
dims it for night flying. The build files (firmware, 3D-printed enclosure, wiring) live
in the trim-indicator project; hardware verification is pending.

## Install

1. Download the [latest release](https://github.com/flyingsotong/trim-zero/releases/latest)
   zip.
2. Install the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
   if it is not already present.
3. Run `TrimZero.exe`. The executable is unsigned, so Windows SmartScreen may warn on
   first run.

## Verify the download

Each release note carries the SHA256 of its zip. To check a download:

```powershell
Get-FileHash .\TrimZero-0.2.2-win-x64.zip -Algorithm SHA256
```

Compare it with the hash in the [release notes](https://github.com/flyingsotong/trim-zero/releases/latest).
Substitute the file name you actually downloaded.

## Setup

1. In MSFS Controls, clear your wheel's **Elevator Trim Axis** binding. Two writers will
   fight if the sim still binds the axis.
2. In Trim Zero's settings, choose your wheel under **DEVICE**, then the trim axis under
   **AXIS**. The app auto-detects a device named Meza or Trim; anything else is one
   click away.
3. Start the sim and load a flight.
4. In settings, roll to full nose-down and press **SET**; roll to full nose-up and press
   **SET**. This measures the wheel's real stops.
5. Set the aircraft to takeoff trim, park the wheel on the TAKE OFF mark, press
   **ZERO**.
6. Fly. ZERO re-datums at any time; the drift tells you when to.

## How it writes trim

It writes `ELEVATOR TRIM POSITION` in radians, always from the sim's live value plus a
delta. It never writes the wheel's absolute angle. On the C172, `ELEVATOR TRIM PCT` is
readable but a data write is ignored; POSITION is the control.

## Build

- .NET 8 SDK
- The two x64 SimConnect files in `lib/`; see [lib/README.md](lib/README.md)
- `dotnet build -c Release`

## Status

v0.2.3, November 2026. Verified against MSFS 2024 with the Meza in the C172: a ground
ZERO records the mark, an in-flight ZERO leaves the takeoff datum and the saved count
alone, and a reload restores the band. Two full flights with the app as the only writer,
in and out of the autopilot, with no pitch change on disconnect. The A32 Vixxen path and
the return to the C172 work, with the per-aircraft datum and direction restored. The
Meza is the tested wheel; other DirectInput analogue wheels are selected under DEVICE
and AXIS, and reports are welcome. Minimize sends the window to the tray's hidden-icon
overflow, and Start with Windows begins there with no window and no taskbar button; the
full logout/login cycle isn't tested. Other aircraft use the same neutral and limit
variables; please report differences.

## Privacy

No network, no telemetry, no updater. Settings live in
`%LOCALAPPDATA%\TrimZero\settings.json`. The only outbound action is the feedback link,
which opens your mail client.

## Support

Trim Zero is free, with no telemetry and no upsell. If it saved you a bad flight, you
can leave something in the tip jar: https://magentadebrief.com/donate/

## License

MIT. Not affiliated with Meza or Microsoft. Trim Zero is a Magenta Debrief project.

## Feedback

alan@magentadebrief.com

## More Magenta Debrief Tools

Free, focused MSFS 2024 utilities — no telemetry, no bloat ([magentadebrief.com](https://magentadebrief.com) · [Flightsim.to](https://flightsim.to/profile/magentadebrief)):

- **[Magenta MGX1000](https://github.com/flyingsotong/magenta-mgx1000)** ([Flightsim.to](https://flightsim.to/addon/123729/magenta-mgx1000)) — Universal MSFS bridge for the MOZA MGX1000 panel
- **[Magenta Add-On Manager](https://github.com/flyingsotong/magenta-addon-manager)** ([Flightsim.to](https://flightsim.to/addon/123728/magenta-add-on-manager)) — Minimal Community folder toggle manager
- **[Magenta Bridge for Octavi IFR-1](https://github.com/flyingsotong/magenta-bridge-octavi-ifr1)** — Direct HID client for the Octavi IFR-1 panel

---

<p align="center">
  <a href="https://magentadebrief.com">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/magenta-lockup-dark.png">
      <img src="docs/magenta-lockup-light.png" alt="Magenta Debrief" width="200">
    </picture>
  </a>
</p>

The Magenta Debrief name and logo are trademarks of Magenta Debrief and are not covered
by the MIT licence.
