# Tweak list

**English** | [Deutsch](de/Tweak-Liste.md)

All tweaks in version 1.1.0 with rating, explanation, exact values and sources. The [README](../README.md) gives a short overview.

**V1** = [Fortnite Optimization Guide](https://www.youtube.com/watch?v=CjHvpGGmRp8) · **V2** = [Windows 11 For Gaming](https://www.youtube.com/watch?v=Ntkc6PeImhU) · **Own** = own research

## Ratings

| Rating | Meaning | Selected by |
|---|---|---|
| ✅ **Recommended** | useful, or could improve performance | all three buttons |
| ⚠ **Optional** | matter of taste or for a special purpose, no gain in games expected | "Recommended + Optional" and "All" |
| ⛔ **Not recommended** | clear drawback or no effect | only "All" |

Whatever carries 🎮 is selected only by "All", regardless of its rating.

🔒 lowers security · 🎮 may affect anti-cheat · 🧪 not yet tested on real hardware or for its effect, marked "untested" in the program and not ticked when it opens

The texts in quotation marks are shown in the program.

---

## 1. General (both modes)

### ✅ Recommended

| ID | Tweak | Source | Text in the program |
|---|---|---|---|
| A2 | Turn on Game Mode | V1 8:46, V2 1:04 | "Games get priority over background tasks. Usually already on by default." |
| A3 | Turn on Optimizations for windowed games 🧪 | V1 9:01, V2 1:20 | "Older DirectX games use the faster presentation mode in borderless window mode. Less input lag." |
| A4 | Turn on HAGS 🧪 | V1 9:24, V2 1:35 | "The graphics card schedules part of its work itself. Required for DLSS Frame Generation. It can cause stutter on some PCs. If that happens, turn it off again." |
| A9 | Turn off notifications 🧪 | V2 10:11 | "No pop-ups while you play. You also miss messages from other programs." |
| A14 | Turn off data collection switches | V2 11:22 | "Less data collection by Windows. Does not increase FPS. Online speech recognition no longer works. 'Optional diagnostic data' is locked in Settings." |
| A16b | Turn off "Get me up to date" | V2 12:00 | "Prevents the PC from restarting on its own shortly after an update is installed. Security updates still arrive." |
| A16c | Turn off updates over metered connections | V2 12:00 | "No automatic update downloads over phone hotspots." |
| A17 | Turn off updates from other devices | V2 12:08 | "Your PC no longer uploads updates for other devices. By default, this only happens on the home network, so the effect is small." |
| B1 | Turn off background recording | Own | "Windows no longer records continuously in the background. Manual clip recording still works." |
| B2 | Highest refresh rate 🧪 | Own | "Windows often runs at only 60 Hz, even if your monitor can do more. Reverts after 15 seconds if you do not confirm." |
| B3 | Turn off mouse acceleration | Own | "Same hand movement, same cursor movement. Many games ignore this setting anyway." |
| B5 | Turn off Energy-Efficient Ethernet, for Intel I225/I226 🧪 | Own | "The network adapter no longer goes to sleep during short pauses. The connection drops briefly while the setting is changed." |
| B6 | Reset old timer tweaks | Own | "Removes remnants of earlier tweaks that, according to Microsoft, were intended only for troubleshooting." (only if any are found) |

These tweaks are recommended because they could improve performance. That is plausible in theory, but not proven. The program names the reason too:

| ID | Tweak | Source | Text in the program |
|---|---|---|---|
| A6 | "Ultimate Performance" power plan, desktop | V1 11:52, V2 4:22 | "Keeps the CPU closer to its maximum clock speed. Small tests usually show no difference or only a small difference, with smoother frame pacing in a few cases. Uses more power." **Why:** "The CPU does not have to raise its clock speed first when a game suddenly needs power." |
| A7 | Reduce visual effects | V1 16:50, V2 12:25 | "Cosmetic only: The desktop feels faster. Higher FPS are not proven, but a small effect is possible on weak hardware." **Why:** "Windows has fewer effects to draw." |
| A8 | Turn off transparency and animations | V2 11:04 | same as A7 **Why:** "Windows has fewer effects to draw." |
| A11 | Turn off Dynamic Lighting | V2 10:43 | "Windows no longer controls your RGB lighting. May prevent conflicts with RGB software. Higher FPS are not proven." **Why:** "Windows no longer has to control the lighting in the background." |
| A18 | Games priority "High" | V1 17:47, V2 13:25 | "Only affects programs that register with Windows for this. In a study with Fortnite, Apex, and CS:GO, none of the games did this. As far as known today, it does no harm." **Why:** "Games that register with this service get CPU time sooner." |
| A19 | Win32PrioritySeparation 26 | V1 18:32, V2 13:50 | "According to Microsoft's description, the value 26 (hexadecimal) means the same as the Windows default. So it gives you nothing beyond the normal state." **Why:** "If an earlier tweak changed the value, the game in the foreground gets its usual priority back." |
| A20 | Turn off network throttling | V1 19:23, V2 14:38 | "Lifts a throttle that only starts at around 10,000 packets per second and only during audio or video playback. A better ping is not proven. The video also recommends testing it separately." **Why:** "Network packets are no longer held back when music or a video plays alongside the game." |
| A21 | SystemResponsiveness 10 | V1 20:11, V2 15:24 | "Reserves 10% instead of 20% of CPU time for background tasks. Only affects programs that use the Multimedia Class Scheduler service. Barely noticeable, but safe." **Why:** "Leaves more CPU time for games that use this service." |
| B5 | Turn off Energy-Efficient Ethernet, for all other adapters 🧪 | Own | "Helps if your cable connection stutters or drops. If it runs stably, no difference is expected. A better ping is not proven." Greyed out if the driver does not offer the setting **Why:** "The network adapter does not have to wake up first, which can avoid short delays." |

### ⚠ Optional

| ID | Tweak | Source | Text in the program |
|---|---|---|---|
| A10 | Turn off Bluetooth 🧪 | V2 10:28 | "Bluetooth mice, keyboards, controllers and headsets stop working. May reduce interference when you play over 2.4 GHz Wi-Fi. Higher FPS are not proven." |
| A12 | Turn off "Share across devices" 🧪 | V2 10:51 | "Apps no longer share anything with your other devices. Good for privacy, but higher FPS are not proven." |
| A15a | Turn off cloud search, search history and search highlights 🧪 | V2 11:46 | "Good for privacy, no proven effect on FPS." |
| A15b | Turn on enhanced file search (only opens the setting) | V2 11:46 | "Searches the entire PC. It does not help with gaming and initially uses processing time; according to Microsoft, it pauses under high load. Windows does not let apps reliably change this, so only the setting opens." |
| A16d | Turn off restart notifications 🧪 | V2 12:00 | "You are more likely to miss that an update still needs a restart." |

### ⛔ Not recommended

| ID | Tweak | Source | Text in the program |
|---|---|---|---|
| A5 | Turn off Memory Integrity 🔒🎮 | V1 9:48, V2 2:12 | "Gives a measurable gain when the CPU is the bottleneck: ComputerBase measured around 4% more FPS on average, from -1 to +13% depending on the game. In return you lose a protection against malicious code in the Windows kernel, and some anti-cheats may require the feature. Riot Vanguard, for example, can then only run permanently in the background instead of on demand." |
| A6 | "Ultimate Performance" on laptops | V1, V2 | "Not recommended for laptops: more heat, fan noise, and battery use. Some laptops do not offer the plan at all." |
| A6 | "Ultimate Performance" on Ryzen X3D with two chiplets (e.g. 7950X3D, 9950X3D) | V1, V2 | "The 'Balanced' plan is recommended for this CPU. According to user reports, games otherwise tend to end up on cores without 3D cache." |
| A16a | Turn off updates for other Microsoft products 🧪 | V2 12:00 | "Windows Update then no longer includes updates for Office and other Microsoft programs. It does not help with games." |

**A13 Startup** (V2 10:59): ⚠ a separate list of your startup programs to choose from, nothing ticked in advance. "Recommended" leaves them out, the other two buttons include them. Known anti-cheat programs carry 🎮 and are selected only by "All". The choice is saved the same way Task Manager does it.

**A1 Restore point** (V1 8:21, V2 0:33): built into the program, once before every run.

---

## 2. Formerly in the Chris Titus Tech Tool, built in here

These tweaks appeared in the videos and are missing in Tech Tool 26.12.13. Some of the originals were faulty or could not be undone. In those cases there is a safe variant here, and the difference is named.

| ID | Tweak | Rating | Text in the program | Difference from the original |
|---|---|---|---|---|
| W7 | Turn off GameDVR | ✅ | "Turns off Windows game recording completely. Game Mode stays on. Leave this unticked if you record clips with Win+G." **Why:** "Windows no longer keeps its recording ready while you play." | without three undocumented fullscreen values |
| W15 | Reduce Adobe services | ✅ | "Adobe update services no longer start automatically. Acrobat security updates can then arrive later." **Why:** "Fewer programs run in the background, and no Adobe update starts in the middle of a game." | only two services set to "Manual". The original renames an Adobe program file and can damage Creative Cloud |
| W19 | Terminal starts with PowerShell 7 | ⚠ | "Just a matter of convenience, with no effect on games." | only if PowerShell 7 is installed, otherwise greyed out |
| W20 | Block Edge 🧪 | ⛔ | "Only blocks starting Edge through File Explorer. Edge remains installed and can still be started by other programs. In the EU you can simply uninstall Edge instead." | blocked only for your user, the way Microsoft intends |
| W27 | Turn off Intel remote management service (LMS) 🧪 | ✅ | "Turns off the Intel remote management service, which home users normally do not need. Do not use this on business PCs." **Why:** "One less service runs in the background." | the service is only disabled. The original deletes the service and its files for good |
| W35 | Hibernation as default, laptops only (V1 11:24, V2 3:26) 🧪 | ⚠ | "Can save battery while the laptop is closed. Turns on hibernation and changes the times: display off after 1 minute on battery and 10 minutes on AC power, sleep after 60 minutes. It does not increase FPS." | undoing restores your previous times instead of a fixed 15 minutes |

All other Tech Tool tweaks from the videos can be chosen directly in the tool, using the button.

---

## 3. Nvidia only

| ID | Tweak | Rating | Source | Text in the program |
|---|---|---|---|---|
| N3 | Turn off V-Sync | ✅ | V1 14:16, V2 6:44 | "Less input lag, but the image can tear (tearing). If you use G-SYNC, NVIDIA recommends leaving V-Sync on in the driver." |
| N5 | Low Latency Mode 🎮, **choice:** "On" (✅) or "Ultra" (⚠) | ✅ | V1 14:31, V2 7:15 | "Keeps at most one frame in the queue and can reduce input lag, especially in DirectX 11 games. With NVIDIA Reflex in the game, it probably adds nothing." "The anti-cheat BattlEye advises turning this mode off, because other programs can be closed by mistake while you play." For Ultra: "Can reduce input lag further, but according to the video it costs FPS. It can only be set if your driver allows programs to do so. Otherwise set it in the NVIDIA Control Panel." |
| N7 | Texture filtering quality: "High performance" | ✅ | V1 15:32, V2 8:18 | "Filters textures more coarsely to reduce the load. The gain is usually small, and textures can look slightly blurrier." |
| N1 | Choose the OpenGL graphics card, with several Nvidia cards ⚠ because you have to choose the right one | ✅ | V1 13:28, V2 6:04 | "If you have only one graphics card, no difference is expected. This can help if you have multiple cards." **Why:** "OpenGL games are sure to run on the Nvidia card and not on slower processor graphics." |
| N4 | Turn off antialiasing gamma correction | ⚠ | V1 14:23, V2 6:58 | "Only changes how smoothed edges look. According to the video it neither costs nor gains FPS." |
| N6 | Power management: "Prefer maximum performance" | ✅ | V1 15:12, V2 7:52 | "Keeps the graphics clock high. A 2019 test found almost no FPS gain, but 33 to 42 watts more power use at idle. The video reports smoother frame pacing." On laptops ⛔: "Not recommended on laptops: higher power use and more heat. The video also advises against this." **Why:** "The clock speed does not drop in calm scenes and is there at once when things get busy." |
| N8 | Turn on anisotropic sample optimization | ✅ | V1 15:32, V2 8:33 | "A measurable FPS gain is not proven. With texture filtering quality set to 'High performance', the driver probably enables it anyway." **Why:** "The graphics card does less work when filtering textures." |

All Nvidia tweaks are marked 🧪: on a real card, only reading values and setting V-Sync have been tried so far.

## 4. AMD only

All AMD tweaks also carry the note "Not tested on real AMD hardware." That is why **nothing is ticked when the program opens** until someone has checked it. The three buttons do select them.

| ID | Tweak | Rating | Source | Text in the program |
|---|---|---|---|---|
| B9 | Turn on Radeon Anti-Lag 🎮 | ⚠ | Own | "Reduces input lag when the graphics card is the bottleneck. Turns off Radeon Chill automatically. Only standard Radeon Anti-Lag is set, not the earlier Anti-Lag+, which led to bans in Counter-Strike 2 in 2023." |
| R1 | Turn off AMD Software overlay, ads and animations | ✅ | V1 16:02, V2 8:59 | "Less disruptive while you play. An FPS gain is not proven." **Why:** "No overlay is drawn over the game, and less runs in the background." |
| R2 | Turn off AMD keyboard shortcuts | ⚠ | V1 16:12, V2 9:06 | "Prevents pressing shortcuts by accident. Alt+R and the like no longer work." |
| R3 | Texture filtering quality: "Performance" | ✅ | V1 16:19, V2 9:15 | "Filters textures more coarsely to reduce the load. The gain is probably small; AMD says 'Standard' is the best compromise." **Why:** "The graphics card does less work when filtering textures." |
| R5 | Turn off tessellation | ✅ | V1 16:42, V2 9:39 | "Removes additional geometry details. In an older game, this gave up to 26% more FPS on older cards. Surfaces can look flatter, and there are no measurements for new games." **Why:** "The graphics card has fewer geometry details to calculate." |

For R1 to R3 the program can only check whether the value is saved, not whether the driver uses it. The result says so.

---

## 5. Notes instead of tweaks

| ID | Note | What the program shows |
|---|---|---|
| A22 | **XMP / EXPO / DOCP** (V1 20:37, V2 15:42) ✅ | current RAM speed and "Check whether your RAM runs at the speed you paid for." |
| A24 | **Above 4G Decoding and Resizable BAR** (V1 21:51, V2 17:06) ✅ | state, if it can be read. "Usually improves performance, but some older games run slightly slower." |
| A23 | **Turn off SMT / Hyper-Threading with 8 or more cores** (V1 21:32, V2 16:33) ⚠ | state on or off. "Mixed results: A Ryzen 7 9700X was around 2.5% faster on average without SMT, while X3D models were often just as fast or slower. Only useful if you run your own before-and-after test." |
| B7 | **Windows update KB5127648** (Own) | fixes mouse stutter in some games. Only shown if it is missing |
| B8 | **Game filters in the NVIDIA app** (Own, Nvidia only) | "Can reduce FPS when it is on. Please check it in the NVIDIA app." |

**Not included:** ExitLag (V1 4:26). That is paid advertising for a third-party service, not a tweak. Also all Fortnite settings, because they belong to one game, and G-SYNC/FreeSync.

---

## 6. Technical values

`CV` = `Software\Microsoft\Windows\CurrentVersion`. DWORD unless stated otherwise. If a value did not exist before, it is deleted when you undo the tweak.

| ID | Change | Takes effect |
|---|---|---|
| A2 | `HKCU\Software\Microsoft\GameBar` `AutoGameModeEnabled`=1 | restart the game |
| A3 | `HKCU\Software\Microsoft\DirectX\UserGpuPreferences` `DirectXUserGlobalSettings` (REG_SZ): part `SwapEffectUpgradeEnable=1;`, the rest is kept | restart the game |
| A4 | `HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers` `HwSchMode`=2 | restart |
| A5 | `HKLM\SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity` `Enabled`=0. Greyed out if `Locked`=1. Checked through WMI `Win32_DeviceGuard` | restart |
| A6 | `powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61`, activate, check with `powercfg /l` | immediately |
| A7 | Windows API `SystemParametersInfo` for each effect; thumbnails, window contents while dragging and font smoothing stay unchanged | immediately, partly after signing in again |
| A8 | `HKCU\CV\Themes\Personalize` `EnableTransparency`=0; animations through `SPI_SETCLIENTAREAANIMATION` | immediately |
| A9 | `HKCU\CV\PushNotifications` `ToastEnabled`=0 | after signing in again |
| A10 | WinRT `Windows.Devices.Radios`. Extra question if a mouse or keyboard uses Bluetooth | immediately |
| A11 | `HKCU\Software\Microsoft\Lighting` `AmbientLightingEnabled`=0 | not known |
| A12 | `HKCU\CV\CDP` `RomeSdkChannelUserAuthzPolicy`=0, `CdpSessionUserAuthzPolicy`=0 | after signing in again |
| A14 | `HKCU\CV\AdvertisingInfo` `Enabled`=0; `HKCU\Control Panel\International\User Profile` `HttpAcceptLanguageOptOut`=1; `HKCU\CV\Explorer\Advanced` `Start_TrackProgs`=0; `HKCU\CV\ContentDeliveryManager` `SubscribedContent-338393Enabled`, `-353694Enabled`, `-353696Enabled` = 0 (suggestions in Settings); `HKCU\Software\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy` `HasAccepted`=0; `HKCU\Software\Microsoft\InputPersonalization` `RestrictImplicitInkCollection`=1, `RestrictImplicitTextCollection`=1, `…\TrainedDataStore` `HarvestContacts`=0; `HKCU\Software\Microsoft\Personalization\Settings` `AcceptedPrivacyPolicy`=0; `HKCU\CV\Privacy` `TailoredExperiencesWithDiagnosticDataEnabled`=0; `HKCU\Software\Microsoft\Input\TIPC` `Enabled`=0; `HKCU\Software\Microsoft\Siuf\Rules` `NumberOfSIUFInPeriod`=0; `HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection` `AllowTelemetry`=1 (required data only; turning it off completely only works in Enterprise) | immediately up to signing in again |
| A15a | `HKCU\CV\SearchSettings` `IsDynamicSearchBoxEnabled`, `IsDeviceSearchHistoryEnabled`, `IsMSACloudSearchEnabled`, `IsAADCloudSearchEnabled` = 0. SafeSearch stays unchanged, its value is not confirmed | immediately |
| A16 | `HKLM\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings` `AllowMUUpdateService` (a, also through the Windows Update interface), `IsExpedited` (b), `AllowAutoWindowsUpdateDownloadOverMeteredNetwork` (c), `RestartNotificationsAllowed2` (d) = 0 | immediately |
| A17 | `HKLM\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization` `DODownloadMode`=0. The switch in Windows Settings is detected too (`HKU\S-1-5-20\CV\DeliveryOptimization\Settings` `DownloadMode`=0) | immediately |
| A18 | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games` `Scheduling Category` (REG_SZ)=`High` | restart |
| A19 | `HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl` `Win32PrioritySeparation`=0x26. 2 means the same and is left as it is | immediately |
| A20 / A21 | `…\Multimedia\SystemProfile` `NetworkThrottlingIndex`=0xFFFFFFFF (default 10) / `SystemResponsiveness`=10 (default 20) | restart |
| B1 | `HKCU\CV\GameDVR` `HistoricalCaptureEnabled`=0 | restart the game |
| B2 | Windows API `ChangeDisplaySettingsEx`, same resolution and color depth | immediately |
| B3 | `SPI_SETMOUSE` {0,0,0} (default {6,10,1}) | immediately |
| B5 | Network adapter property `*EEE` = 0 (standardized name, for example on Realtek, Killer, Broadcom and ASIX) or `EEELinkAdvertisement` = 0 (Intel), depending on what the driver offers | immediately, network drops briefly |
| B6 | `bcdedit /deletevalue {current}` for `useplatformclock`, `useplatformtick`, `disabledynamictick`, `tscsyncpolicy` | restart |
| W7 | `HKLM\SOFTWARE\Policies\Microsoft\Windows\GameDVR` `AllowGameDVR`=0; `HKCU\System\GameConfigStore` `GameDVR_Enabled`=0; `HKCU\CV\GameDVR` `AppCaptureEnabled`=0 | restart the game |
| W15 | Services `AdobeUpdateService`, `AdobeARMservice` set to Manual, only if present | immediately |
| W19 | Windows Terminal `settings.json`: only `defaultProfile`, backed up first | immediately |
| W20 | `HKCU\CV\Policies\Explorer` `DisallowRun`=1 and subkey `DisallowRun` with `msedge.exe`; existing entries are kept | after signing in again |
| W35 | `powercfg /hibernate on`; `/change standby-timeout-ac` and `-dc` 60, `monitor-timeout-ac` 10, `monitor-timeout-dc` 1 | immediately |
| W27 | Stop and disable the service `LMS`, only if it is from Intel | immediately |
| N1 | `0x20D0F3E6`, only text that the driver itself provides | restart the game |
| N3 | `0x00A879CF`=0x08416747 | restart the game |
| N4 | `0x107D639D`=0 | restart the game |
| N5 | "On": `0x007BA09E`=1. "Ultra": also `0x10835000`=1; newer drivers no longer offer this ID, then it is greyed out | restart the game |
| N6 | `0x1057EB71`=1 | restart the game |
| N7 / N8 | `0x00CE2691`=0x14 / `0x00E73211`=1 | restart the game |
| R1 | `HKCU\Software\AMD\DVR` `ShowRSOverlay`; `HKCU\Software\AMD\CN` `AllowWebContent`, `AnimationEffect`, `SystemTray` (REG_SZ `false`), `CN_Hide_Toast_Notification` (`true`) | not known |
| R2 | `HKCU\Software\AMD\DVR` `HotkeysDisabled`=1 | not known |
| R3 | `HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\NNNN\UMD` `TFQ`=`32 00` (REG_BINARY) | not known |
| R5 / B9 | ADLX: tessellation mode 2, level 1 / Anti-Lag on, level 0 | immediately |

The Nvidia numbers are settings in the global driver profile, set through NVIDIA's official interface. Game profiles can override them.

---

## 7. Removed since version 0.1.0

Old backups can still be undone.

| Tweak | Reason |
|---|---|
| Turn off Wi-Fi Sense | Microsoft removed the feature back in 2016 |
| Turn off HomeGroup | no longer exists since Windows 10 version 1803 |
| Shader cache 10 GB | the driver default is larger by now, the tweak would have shrunk the cache |
| Win32PrioritySeparation 24, 14, 29, 40, 37 | give the game less priority or have no known meaning |
| Turn off fullscreen optimizations | the value is undocumented and an effect is not proven. For a single game it works through Properties > Compatibility |
| AMD: Turn on surface format optimization | no source for its effect, users report image errors |

---

## 8. Sources

- **Windows:** [Common settings](https://learn.microsoft.com/en-us/windows/apps/develop/settings/settings-common), [Windows 11](https://learn.microsoft.com/en-us/windows/apps/develop/settings/settings-windows-11), [Privacy](https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services), [Search](https://learn.microsoft.com/en-us/troubleshoot/windows-client/shell-experience/windows-search-performance-issues), [Delivery Optimization](https://learn.microsoft.com/en-us/windows/deployment/do/waas-delivery-optimization-reference), [Fullscreen optimizations](https://devblogs.microsoft.com/directx/demystifying-full-screen-optimizations/)
- **Memory Integrity:** [Microsoft](https://learn.microsoft.com/en-us/windows/security/hardware-security/enable-virtualization-based-protection-of-code-integrity), [Rollout from October 2026](https://techcommunity.microsoft.com/blog/windows-itpro-blog/expanding-memory-integrity-protection-across-windows-devices/4551984), [ComputerBase](https://www.computerbase.de/2024-09/benchmarks-windows-11-23h2-kb5041587-24h2-hvci/)
- **Registry tweaks:** [Multimedia Class Scheduler service](https://learn.microsoft.com/en-us/windows/win32/procthread/multimedia-class-scheduler-service), [Study on games](https://djdallmann.github.io/GamingPCSetup/CONTENT/RESEARCH/WINSERVICES), [Time slices](https://learn.microsoft.com/en-us/archive/blogs/embedded/master-your-quantum), [Network throttling](https://learn.microsoft.com/en-us/archive/blogs/markrussinovich/vista-multimedia-playback-and-network-throughput)
- **Power plan:** [XDA](https://www.xda-developers.com/this-hidden-windows-11-power-plan-improved-my-games-performance/), [XDA on X3D](https://www.xda-developers.com/your-high-performance-power-plan-might-be-hurting-your-cpus-gaming-performance)
- **BIOS:** [SMT 9700X](https://techpowerup.com/review/amd-ryzen-9-9700x-performance-smt-disabled/), [SMT 9950X3D](https://redgamingtech.com/?p=17011), [Resizable BAR](https://www.club386.com/resizable-bar-on-or-off/)
- **Nvidia:** [Setting IDs](https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h), [Shader cache](https://nvidia.custhelp.com/app/answers/detail/a_id/5735/), [Latency](https://www.nvidia.com/en-us/geforce/guides/system-latency-optimization-guide), [Low Latency](https://www.nvidia.com/en-us/geforce/news/gamescom-2019-game-ready-driver/), [Low Latency and BattlEye](https://www.battleye.com/support/faq/), [Power mode](https://www.thefpsreview.com/2019/12/04/nvidia-geforce-driver-power-mode-settings-compared/)
- **AMD:** [Graphics settings](https://www.amd.com/en/resources/support-articles/faqs/DH3-012.html), [Anti-Lag](https://www.amd.com/en/products/software/adrenalin/radeon-software-anti-lag.html), [ADLX](https://github.com/GPUOpen-LibrariesAndSDKs/ADLX)
- **Single items:** [A10 Bluetooth, Intel](https://www.intel.com/content/www/us/en/support/articles/000005821/network-and-i-o/wireless.html), [A11 lighting](https://support.microsoft.com/windows/hardware/input-devices/control-dynamic-lighting-devices-in-windows), [B5 Intel I226](https://www.intel.com/content/www/us/en/support/articles/000093989/ethernet-products.html), [B6 timers](https://learn.microsoft.com/en-us/windows-hardware/drivers/devtest/bcdedit--set), [B7 mouse stutter](https://www.windowslatest.com/2026/10/14/microsoft-admits-a-windows-11-bug-is-causing-stutter-in-games-and-its-not-your-mouse-or-drivers-fault/), [B8 game filters](https://www.tomshardware.com/pc-components/gpus/we-tested-nvidia-app-performance-problems-games-run-up-to-15-percent-slower-with-the-app), [W15 Adobe](https://www.adobe.com/devnet-docs/acrobatetk/tools/PrefRef/Windows/Updater-Win.html), [W20 Edge](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-shellcommandpromptregedittools), [W27 Intel LMS](https://cdrdv2-public.intel.com/841935/intc-sa-00075_mitigation_guide-r1.2.pdf)
- **Chris Titus Tool:** [Old definitions](https://github.com/ChrisTitusTech/winutil/blob/25.12.01/config/tweaks.json), [current version](https://github.com/ChrisTitusTech/winutil/blob/26.12.13/config/tweaks.json)

**Read only as search excerpts,** because the sites blocked access: NVIDIA's shader cache article, AMD's help pages, the Nvidia power mode test, TechPowerUp on the 720p average. These points are therefore less well confirmed.
