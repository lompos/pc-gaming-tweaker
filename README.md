# PC Gaming Tweaker

**English** | [Deutsch](docs/de/README.md)

A program for Windows 11 with vetted settings for gaming. It detects your graphics card, shows for every tweak whether it is already set and what it really does, and can undo everything.

![The main window in Nvidia mode](docs/images/main-window-en.png)

**Don't expect miracles.** Many well-known tweaks do little or nothing on a healthy Windows. The program tells you what speaks for and against each one.

> **Use at your own risk.** The program changes settings in Windows and in the graphics driver. Read the explanation before you tick something, and change only a few things at a time.

## Requirements

- Windows 11 (64-bit). The program does not start on Windows 10.
- an account with administrator rights
- internet only for the driver page, the sources and the Tech Tool

## Installation and use

1. Download `PC-Gaming-Tweaker.exe` from the latest [release](https://github.com/lompos/pc-gaming-tweaker/releases) and double-click it. You don't need to install anything else.
2. Confirm the prompt for administrator rights. Without them, the program offers to open in test mode.
3. The program starts in English. Click **DE** at the top right for German. It remembers your choice.
4. Check at the top whether your graphics card is correct. You can switch the mode.
5. Select tweaks, one by one or with one of the [three buttons](#the-three-buttons). When the program opens, only tweaks that are recommended and tested are ticked. The symbol on the right explains the reason, by hovering or clicking.
6. The current state is shown on the right:
   - **already set**: whether by this program, by hand or by other software
   - **already the default**: nothing is saved, but the default already fits
   - **partly set**: the program only adds what is missing
   - **set, active after a restart**
   - **can't be determined**: the program does not guess, it tells you.
7. Press **Start**. At the end you see what worked, what was already set and what needs a restart.

Just looking around: start the file with `--test-mode`. Nothing will be changed.

### The three buttons

| Button | Selects |
|---|---|
| **Recommended** | all recommended tweaks |
| **Recommended + Optional** | also all optional tweaks and your startup programs |
| **All** | every tweak that is possible on this PC, including those that are not recommended |

- The buttons only select. Nothing is applied until you press **Start**.
- Each click replaces the previous selection. After that you can still tick and untick single tweaks.
- Only tweaks that fit your graphics card and your PC are selected.
- **Anti-cheat:** tweaks that may affect anti-cheat are selected only by **All**, and then with a clear warning.
- Tweaks marked "untested" are selected too. The program tells you how many there are before it starts.

### Windows warns on first start

The program has no purchased certificate, so Windows does not know the publisher.

- **SmartScreen ("Windows protected your PC"):** click **More info**, then **Run anyway**. Feel free to compare the SHA-256 checksum with the one in the release first, for example with `Get-FileHash .\PC-Gaming-Tweaker.exe` in PowerShell.
- **Smart App Control:** This feature can be active on a freshly installed Windows 11 and block the program completely. There is no exception for single programs. Whether you turn it off is your decision: it lowers the protection against unknown programs.

## What it can do

- Nvidia mode, AMD mode and "General only". Tweaks for the other brand are neither shown nor run.
- Detects network adapters from Realtek, Intel, Killer, Broadcom and others. What counts is what the installed driver offers, not the name of the adapter.
- Checks the graphics driver, no matter how it was installed. If it is missing, the program still opens and only locks the driver tweaks.
- Turns off startup programs, the same way Task Manager does.
- Notes on XMP/EXPO, Resizable BAR, Secure Boot and similar. The program never changes anything in the BIOS.
- Opens the latest version of the [Chris Titus Tech Tool](https://github.com/ChrisTitusTech/winutil) if you want. This program can't undo what you change there.

## Tweaks

✅ recommended, ⚠ optional, ⛔ not recommended, 🔒 lowers security, 🎮 may affect anti-cheat, 🧪 not yet tested on real hardware or for its effect, and therefore not ticked when the program opens.

"Recommended" also includes tweaks that could improve performance in theory but have no proven effect. The program says so for each of them.

Reasons, sources and exact values are in the [tweak list](docs/tweak-list.md).

### For everyone

| Section | Tweaks |
|---|---|
| Windows | ✅ Turn on Game Mode<br>✅🧪 Turn off notifications<br>✅ Turn off "Get me up to date"<br>✅ Turn off mouse acceleration<br>⚠ Turn on "Do not disturb" (opens the setting)<br>⚠🧪 Turn off Bluetooth<br>✅ Turn off Dynamic Lighting<br>⚠🧪 Turn off restart notifications from Windows Update<br>⚠ Turn on enhanced file search<br>⚠ Terminal starts with PowerShell 7<br>⛔🧪 Turn off updates for other Microsoft products<br>⛔🧪 Block Edge |
| Performance | ✅ Reset old timer tweaks<br>✅ "Ultimate Performance" power plan (laptop ⛔)<br>✅ Reduce visual effects<br>✅ Turn off transparency and animations<br>✅ Games priority "High"<br>✅ Win32PrioritySeparation 26<br>✅ SystemResponsiveness 10<br>✅ Reduce Adobe services<br>✅🧪 Turn off Intel remote management service (LMS)<br>⚠🧪 Hibernation as default (laptop)<br>⛔🔒🎮 Turn off Memory Integrity |
| Graphics | ✅ Turn off background recording<br>✅🧪 Highest refresh rate<br>✅🧪 Turn on Optimizations for windowed games<br>✅🧪 Turn on HAGS (hardware-accelerated GPU scheduling)<br>✅ Turn off GameDVR |
| Network | ✅ Turn off updates over metered connections<br>✅ Turn off updates from other devices<br>✅ Turn off network throttling<br>✅🧪 Turn off Energy-Efficient Ethernet |
| Privacy | ✅ Turn off data collection switches<br>⚠🧪 Turn off "Share across devices"<br>⚠🧪 Turn off cloud search, search history and search highlights |

### Nvidia only

All 🧪: Reading has been checked on a real card, setting so far only for V-Sync.

✅ Turn off V-Sync, ✅🎮 Low Latency Mode, ✅ Texture filtering quality: "High performance", ✅ Choose the OpenGL graphics card (⚠ with several Nvidia cards), ✅ Power management: "Prefer maximum performance" (laptop ⛔), ✅ Turn on anisotropic sample optimization, ⚠ Turn off antialiasing gamma correction

### AMD only

**All 🧪: not tested on real AMD hardware.**

✅ Turn off AMD Software overlay, ads and animations, ✅ Texture filtering quality: "Performance", ✅ Turn off tessellation, ⚠ Turn off AMD keyboard shortcuts, ⚠🎮 Turn on Radeon Anti-Lag

## Risks

- **Turning off Memory Integrity** weakens the protection against malware in the Windows kernel. Some games or anti-cheats require it. That is why the program names this tweak once more before it starts.
- **Low Latency Mode (Nvidia):** The anti-cheat BattlEye [advises turning it off](https://www.battleye.com/support/faq/), because other programs can be closed by mistake while you play. That is why only the button "All" selects it.
- **Blocking Edge** can break links in Windows and some apps.
- Driver tweaks apply to all games. A driver update can reset them.
- Measure for yourself, for example with CapFrameX, and change only a few things at a time.

## Undoing changes

Before the first change, the program creates a restore point and backs up every old value. With **Undo changes** you can restore single tweaks or all of them. If you changed a value yourself afterwards, it asks first.

The backup and logs are in `C:\ProgramData\PC Gaming Tweaker`. Don't delete the folder until you no longer want to undo anything.

If Windows no longer starts properly: in the advanced startup options, choose **System Restore** under **Troubleshoot** and pick the point "PC Gaming Tweaker".

## Known limitations

- The AMD tweaks have never been tested on a real AMD card.
- For some AMD values the program can only check whether they are saved, not whether the driver uses them.
- Game profiles in the Nvidia driver can override the global settings.
- Major Windows updates and driver updates can reset single values. The program shows this the next time you open it.
- Messages that come directly from Windows appear in the language of your Windows.
- Centrally managed company and school PCs can overwrite values again.

## Privacy

The program sends nothing. The logs on your PC contain the Windows version, processor, graphics card and the changed values. Look inside before you attach a log anywhere public.

## Building it yourself

With the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0):

```powershell
dotnet publish src/GamingTweaker -c Release -r win-x64 --self-contained -o publish
```

Tests that really change something only run on a throwaway Windows on GitHub Actions. On your PC, `dotnet test` skips them. How to check the program yourself is described in the [test guide](docs/test-guide.md).

The comments in the source code are in German.

## License

[MIT](LICENSE): You may freely use, change and share the program, without warranty.

## Third-party components

The finished file contains parts of Microsoft .NET. Their licenses are in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) and in the program under "Version". The Chris Titus Tech Tool is not included, the button loads it directly from the project. NVIDIA, AMD, Microsoft and Chris Titus are not affiliated with this program.
