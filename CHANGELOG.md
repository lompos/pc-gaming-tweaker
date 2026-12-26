# Changelog

**English** | [Deutsch](docs/de/CHANGELOG.md)

## 1.1.0

### New

- **Three buttons that choose a selection for you:** "Recommended", "Recommended + Optional" and "All". They only select, nothing is applied until you press "Start". Each click replaces the previous selection, and the number on the button shows how many tweaks fit your PC.
- "Recommended" and "Recommended + Optional" never select tweaks that may affect anti-cheat. "All" does and shows a clear warning, which also appears if you tick such a tweak yourself.
- If one of the buttons is active and you switch between Nvidia and AMD, the matching driver tweaks are selected right away.
- Before the start, the program also lists the startup programs that will be turned off and says how many of the selected tweaks are untested.

### Changed

- 18 tweaks have moved from "Optional" to "Recommended" because they could improve performance. That is plausible in theory, but not proven. The program names the reason for each one:
  - for everyone: "Ultimate Performance" power plan (not on laptops and Ryzen X3D with two chiplets), Reduce visual effects, Turn off transparency and animations, Turn off Dynamic Lighting, Games priority "High", Win32PrioritySeparation 26, Turn off network throttling, SystemResponsiveness 10, Turn off Energy-Efficient Ethernet (now for all adapters), Turn off GameDVR (not on Ryzen X3D with two chiplets), Reduce Adobe services, Turn off Intel remote management service (LMS)
  - Nvidia: Choose the OpenGL graphics card (if there is only one), Power management "Prefer maximum performance" (not on laptops), Turn on anisotropic sample optimization
  - AMD: Turn off overlay, ads and animations, Texture filtering quality "Performance", Turn off tessellation
- All tweaks were checked for anti-cheat again. Low Latency Mode (Nvidia) is now marked, because the anti-cheat BattlEye advises turning it off.
- "Select recommended" and "Select all" are replaced by the new buttons. Within a section you can still select or clear everything.

### Improved

- A graphics card that is disabled in Windows no longer counts when the program chooses between Nvidia and AMD.
- More anti-cheat programs are recognized in the startup list.
- Long questions before the start can be scrolled, so the buttons always stay visible.

## 1.0.0

### Fixed

- **Network adapters from Realtek and other vendors were not detected.** The program only looked for the names "I225" and "I226". Now it asks the installed driver whether it offers Energy-Efficient Ethernet, and also knows Intel's own name for it.
- **Settings that were already in place were not detected.** If a saved value was missing, the tweak always counted as not set, even if the default of Windows or the driver already fit. Now defaults, equivalent values, policies and Windows settings changed by hand count too, and for HAGS and Memory Integrity what is really running. The defaults were read on a fresh Windows 11.
- A stricter setting for diagnostic data is no longer loosened.
- On small or strongly scaled screens the window extended beyond the edge and buttons could not be reached.
- "Start" and "Restore" stayed locked if you made your selection with a screen reader or voice control.
- "Reduce visual effects" also required two effects that had to be turned on. These are now left alone.

### New

- The program is available in English and German, switchable at the top right. The default is English.
- Every tweak shows its state: already set, already the default, partly set, active after a restart, not set or can't be determined.
- The display updates when you return to the program.
- A window with version and licenses.

### Removed

- Turn off Wi-Fi Sense, Turn off HomeGroup: Windows has not had either for a long time.
- Shader cache 10 GB: shrinks the cache with current Nvidia drivers.
- Win32PrioritySeparation 24, 14, 29, 40 and 37: less priority for games or no known meaning. The 26 stays.
- Turn off fullscreen optimizations: undocumented value without a proven effect.
- AMD surface format optimization: no source for its effect, reports of image errors.
- Three side values without a benefit of their own in "Turn off Dynamic Lighting" and "Hibernation as default".

If you set them with version 0.1.0, you can still undo them.

## 0.1.0

First test version, not public.
