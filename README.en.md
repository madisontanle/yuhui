# Yuhui · 余晖

[中文](README.md) | **English**

A sunset-progress desktop widget that lives on the right edge of your screen.

A single solar arc shows **how much daylight is left today** — when the sun rose, when it will set, whether it is early morning, afternoon, golden hour, or blue hour, and **how long until sunset**. With a warm palette that shifts with the light and a locally generated Lofi loop (switch tracks with the mouse wheel), you can **shape your workday around the rhythm of the sun**: start in the morning, stay mindful through the afternoon, wrap up during golden hour, and log off at blue hour. Time stops being just a number and becomes an atmosphere.

Built with **C# / .NET 10 / WPF**. One borderless, translucent, dockable window. Sunset is calculated offline, so it still works without a network connection.

<p align="center">
  <img src="docs/screenshots/main.png" width="320" alt="Yuhui main window" />
  <img src="docs/screenshots/settings.png" width="320" alt="Yuhui settings panel" />
</p>

## Demo

<p align="center">
  <img src="docs/demo.gif" width="360" alt="Yuhui demo: opening and closing the settings panel" />
</p>

## What's new in v1.1.0

- **Nine-stage timeline**: the previous five stages are refined into Pre-dawn / Early morning / Morning / Noon / Early afternoon / Afternoon / Golden hour / Blue hour / Night. The headline now reads "stage · mood line", for example "Golden hour · Softest light".
- **Detached edge progress bar**: when collapsed, the main card hides and only a 9×84 px bar remains at the right edge. Its orange fill tracks daylight progress; hover to expand.
- **Slide animation**: expanding from the edge now uses a 220 ms eased slide, making collapse and hourly peeks feel smoother.
- **Boundary fixes**: morning is no longer mislabeled as afternoon; noon, early afternoon, and golden hour are derived from solar noon and day length.
- **Version**: assembly version bumped to `1.1.0`.

## Features

### See how much of today is left

- **Sunset progress arc**: a Bezier arc spans sunrise to sunset. The sun marker follows the current time, with sunrise, sunset, and the daylight percentage shown below.
- **Sunset countdown**: the top-right corner always shows "X h Y m until sunset", giving you a quantified sense of the remaining daylight.
- **Stage headline**: the stage switches automatically based on the sun's position and local time, paired with a short mood line.
- **Live clock + sunrise/sunset times**: current time, today's sunrise, and today's sunset are visible at a glance.

### The nine-stage timeline

| Stage | Trigger | Mood line |
| --- | --- | --- |
| Pre-dawn | Before sunrise | Daylight is approaching |
| Early morning | Sunrise – 10:30 | First light |
| Morning | 10:30 – 12:00 | Light is building |
| Noon | 12:00 – solar noon + 40 min | Brightest light |
| Early afternoon | Solar noon + 40 min – 15:00 | Light starts to warm |
| Afternoon | 15:00 – golden hour start | Daylight still stretches wide |
| Golden hour | 45–90 min before sunset (12% of day length) | Softest light |
| Blue hour | Up to 35 min after sunset | The sky quietly closes |
| Night | More than 35 min after sunset | See you tomorrow |

> The golden-hour start adapts to the day length (12% of daylight, clamped to 45–90 minutes). Solar noon is derived from sunrise and sunset, so stage boundaries shift with the season and latitude.

### Detached edge progress bar

With "Auto-hide at the right edge" enabled, the main card hides when the mouse leaves and leaves a **9×84 px** bar at the right edge:

- The orange fill height equals the current daylight progress, so you can see how far the day has gone even while busy.
- Hover the bar and the main card slides out from the edge over 220 ms; move away and it tucks back.
- With "Slide out on the hour" enabled, the card still peeks once every hour and then retracts.
- While collapsed, clicking the tray icon expands the card directly.

### Mood and atmosphere

- **Light-responsive colors**: the card background shifts from clear teal-green to warm apricot as the day progresses, getting warmer near sunset.
- **Built-in Lofi radio**: 9 channels (Chillhop, Late night vibes, Hip hop radio, Relaxing beats, Coffee shop radio, Videogame lofi, Space ambient, Sad & sleepy, Lofi synthwave). Tracks are synthesized locally as 28-second loops and cached; no network is required. Hover the ▶ button and scroll to cycle channels — Chillhop for deep work, Space ambient to wind down.
- **Local and online sources**: loop a local audio file, or open the lofi.cafe online radio.

### Location and weather

- **Automatic location and weather**: when online, the app resolves your city via IP, then fetches today's sunset time and cloud cover from an open weather API. The weather line changes accordingly. If the network or API fails, it silently falls back to the offline NOAA solar-position algorithm.
- **Manual city**: built-in coordinates for Hangzhou, Shanghai, Beijing, and Chengdu, switchable at any time.

### Desktop behavior

- **Edge docking**: sits against the right edge and collapses to the edge progress bar when the mouse leaves.
- **Click-through**: enable it to ignore desktop clicks (`WS_EX_TRANSPARENT`) and keep the widget purely visual.
- **Opacity**: continuously adjustable from 35% to 100%.
- **Launch at login / always on top**: startup is written to the current user's `Run` registry key; no system-level changes.
- **Tray icon**: show/hide the window, pin it to the edge, toggle click-through, or quit.
- **Remembered preferences**: all settings live in `yuhui.settings.json` next to the executable and are restored on the next launch.

## Quick start

### Run the prebuilt binary

1. Install the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows x64).
2. Run `release/win-x64/Yuhui.exe`.

The `release/win-x64` folder in this repository is a ready-to-run framework-dependent build. You can also download the packaged `Yuhui-v1.1.0-win-x64.zip` from GitHub Releases.

### Build from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
# Debug run
dotnet run --project source/Yuhui.csproj

# Produce a distributable framework-dependent build
dotnet publish source/Yuhui.csproj -c Release -r win-x64 --self-contained false -o release/win-x64
```

## Usage

| Action | Result |
| --- | --- |
| Drag the card | Move the window anywhere |
| Click ▶ / Ⅱ | Play or pause Lofi |
| Scroll on ▶ | Cycle built-in channels |
| Click ⋯ | Open settings (the window snaps back to the right edge) |
| Move the mouse out | Collapse to the edge progress bar when auto-hide is on |
| Hover the edge bar | Slide the main card out |
| Click the tray icon | Show/hide the window; expand directly when collapsed |
| Right-click the tray icon | Pin to edge, click-through, quit |

## Implementation overview

```
source/
├─ App.xaml / App.xaml.cs          # App entry, tray icon and menu
├─ MainWindow.xaml                 # Borderless translucent window and all UI elements
├─ MainWindow.xaml.cs              # Time loop, solar arc, stages, docking, click-through, topmost
├─ EdgeProgressWindow.cs           # Detached edge progress bar and expand event
├─ SolarCalculator.cs              # NOAA solar-position approximation (offline sunrise/sunset)
├─ LocationWeatherService.cs       # IP geolocation + weather API, with caller-side fallback
├─ BuiltInLofiLibrary.cs           # 9 presets and real-time WAV synthesis
├─ PreferencesStore.cs             # Reads/writes yuhui.settings.json
└─ app.manifest                    # asInvoker manifest
```

- The UI refreshes every 20 seconds. The arc places the sun using a quadratic Bezier parametric equation and renders progress with `StrokeDashOffset`.
- Stage boundaries use both local time and solar noon: morning, noon, and early afternoon use fixed clock boundaries, while afternoon and golden hour use daylight ratios, so morning is never mislabeled as afternoon.
- When collapsed, the main window calls `Hide()` and a separate `EdgeProgressWindow` shows daylight progress. Hovering raises `ExpandRequested`, and the main window slides back with a `DoubleAnimation`.
- Built-in audio makes no network requests: each track is synthesized sample by sample from preset scale, tempo, and space parameters, written to `generated-audio/<channel>.wav`, and looped by `MediaPlayer`.
- Location failures and weather timeouts (8 seconds) fall back silently without interrupting you with dialogs.

## Data and privacy

- Settings: `yuhui.settings.json`, next to `Yuhui.exe`.
- Generated audio: `generated-audio/`, next to `Yuhui.exe`; safe to delete at any time.
- Network access only happens when "Automatically get location and weather" is enabled: first an IP geolocation API for city and coordinates, then an open weather API for sunset time and cloud cover. Disable it and the app is fully offline, using only the local solar algorithm.

## Known limitations

- Windows only (WPF + Win32 APIs).
- Automatic location depends on a third-party IP geolocation service; if it is unreachable, the app falls back to the manual city.
- When collapsed, the main window is hidden and only a 9 px bar remains at the right edge; other windows on that edge may cover it.

## License

MIT License
