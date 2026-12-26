# Test guide

**English** | [Deutsch](de/Testanleitung.md)

Allow about 20 minutes. Save your open work first. Write down anything that differs and look at the log (`C:\ProgramData\PC Gaming Tweaker\Logs`). It contains details about your hardware. Check it before you attach it anywhere public.

## 1. Look around without risk

1. Open PowerShell in the folder of the file and enter `.\PC-Gaming-Tweaker.exe --test-mode`.
2. Are the graphics card, driver version and Windows version at the top of the window correct?
3. Is the right mode selected? Switch it: do the tweaks of the other brand disappear, and does a warning appear?
4. Click **Recommended**, **Recommended + Optional** and **All** one after the other. The selection must change completely each time, and only with "All" may the anti-cheat warning appear. Then "Start test run": the result must say that nothing was changed.
5. Does the state on the right match? Compare a few tweaks with Windows Settings, for example Game Mode, notifications and HAGS.
6. **Network** > **Turn off Energy-Efficient Ethernet**: Is your network adapter named there? Compare with Device Manager > network adapter > **Advanced** > "Energy-Efficient Ethernet".
7. Click **DE** and **EN** at the top right. All texts must change at once and your selection must stay.

## 2. On a fresh Windows (Windows Sandbox)

The sandbox is a fresh Windows that disappears when you close it. It has no real graphics card, so it checks the start and the general tweaks.

Turn it on once (not available in Windows Home), then restart. PowerShell as administrator:

```powershell
Enable-WindowsOptionalFeature -Online -FeatureName "Containers-DisposableClientVM" -All
```

1. Open "Windows Sandbox" from the Start menu.
2. Copy the .exe on your PC (Ctrl+C) and paste it onto the desktop of the sandbox (Ctrl+V).
3. Start it there. Does it open without installing anything else?
4. Run the recommended tweaks, then undo them all. If the restore point does not work in the sandbox, the program must ask whether to continue anyway.

## 3. On your PC

1. Start the program normally, keep the preselection, press **Start**.
2. Does anything fail? Does the result mention a restore point?
3. Press **Start** again: everything must show "was already set".
4. Restart and open the program again. Do all applied tweaks show "already set"?
5. **Undo changes**, select all. After that, everything must be as before.

### Nvidia

1. First look at **Manage 3D settings** > **Global Settings** in the NVIDIA Control Panel and take a photo.
2. In the program, choose these tweaks under **Graphics**: Turn off V-Sync, Low Latency Mode, Texture filtering quality: "High performance".
3. Close the Control Panel and open it again. It must show: Vertical sync **Off**, Low Latency Mode **On**, Texture filtering - Quality **High performance**.
4. Undo the changes and compare with the photo.
5. HAGS: apply, restart, check under **Settings > System > Display > Graphics**.

### AMD

The AMD tweaks have never been tested on a real card. Test them one by one.

1. Take a photo of the settings in AMD Software under **Gaming > Graphics**.
2. Apply **Turn on Radeon Anti-Lag** and **Turn off tessellation**. Open AMD Software again: Anti-Lag must be on, tessellation must be set to "Override application settings" and "Off".
3. Apply texture filtering, overlay and shortcuts, restart and check in AMD Software.
4. Undo everything and compare with the photo.
5. Does your game with anti-cheat still start normally?

### Laptop

Does the program show "Laptop" at the top? Are "Ultimate Performance" and "Prefer maximum performance" listed under "Not recommended"?

## 4. Does it help?

Measure the same spot in the game three times with [CapFrameX](https://www.capframex.com/), before and after. Compare the average and the 1% low. Differences below about 3% are usually chance.
