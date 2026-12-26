# Changelog

**English** | [Deutsch](docs/de/CHANGELOG.md)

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
