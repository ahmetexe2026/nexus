<p align="center"><img src="docs/img/logo.png" width="120" alt="NEXUS"></p>
<h1 align="center">NEXUS Performance Center</h1>
<p align="center">Fans, power modes, GPU, battery and themes for HP Victus and OMEN laptops, in one app.</p>
<p align="center">
  <a href="https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Kurulum.exe"><b>⬇ Download for Windows</b></a> ·
  <a href="https://www.virustotal.com/gui/file/4c97631721e0a1a1092d0affb249db90f218077d583e3c470cbe0d0efc7886f4">🛡 VirusTotal: 0 / 70</a> ·
  <a href="README.tr.md">Türkçe</a>
</p>

<p align="center"><img src="docs/img/en/panel.jpg" width="800" alt="NEXUS dashboard"></p>

> **Tested on one laptop:** HP Victus 16-s0xxx (board 8BD4, Ryzen 7 7840HS, RTX 4070 Laptop).
> Support for 111 other Victus and OMEN boards is experimental. If yours is one of them, start with **Fans & Cooling → Fan test & report**.

## Features

| | |
|---|---|
| **4 power modes** | Quiet, Balanced, Performance, Maximum. Windows power plan, HP BIOS thermal mode and GPU power change together; screen brightness stays put. |
| **NEXUS × AI** | Watches load, games, temperature and battery to pick the mode, wattage and fans, and learns your favourite mode for each app. |
| **NEXUS × AEGIS** | Battery shield: its own power plan, 60 Hz, a 10 W / 55°C cap on battery, fans locked to Quiet, background apps slowed down, Wallpaper Engine paused. Downloads are not touched. |
| **Fan control** | Auto, Quiet (up to 2500 rpm below 55°C, normal curve above), Maximum, Manual, Smart Curve and AI. At 92°C CPU or 85°C GPU the fans go to full speed even in Manual, Curve and Quiet. |
| **Game mode** | Maximum mode, NVIDIA GPU and network priority when a game starts. |
| **In-game panel (Shift+F2)** | Draggable panel with FPS, temperatures, fans and ping, also in fullscreen games. |
| **NEXUS × FALCON** | Smoothness mode, frame time tracking, on-screen crosshair, cm/360 calculator and a training centre with aim, reaction and mouse Hz tests. |
| **Game report** | Records FPS, temperatures and usage of every session, shows what limited your FPS and what changed since the last one. |
| **GPU overclock** | NVIDIA core and memory. With AI on it adapts to load and temperature. After an unexpected shutdown it stays off until you approve it. |
| **Disk cleanup** | Shows what is deleted and from where, and you can keep what you want. Project files in Temp (.blend, .aep, .psd…) are left alone. |
| **Internet Boost** | Gives priority to the app you pick and limits the upload speed of the others. |
| **Keyboard light** | RGB colours and effects through the HP BIOS, no extra software. |
| **Undo everything** | Backs up your system settings on first install. One button, or uninstalling, undoes what NEXUS changed. |
| **159 themes** | 50 anime characters, 30 Cyberpunk Edgerunners, 13 Purple Anime, dragon and Japanese themes, with translucent cards. |
| **19 languages** | English, Turkish, German, Japanese, Arabic, Spanish and more, one click in Settings. |

| | |
|---|---|
| ![NEXUS × AI](docs/img/en/ai.jpg) | ![Fans & Cooling](docs/img/en/fan.jpg) |
| ![AEGIS](docs/img/en/aegis.jpg) | ![Themes](docs/img/en/tema.jpg) |
| ![Languages](docs/img/en/dil.jpg) | ![Splash screen](docs/img/en/acilis.jpg) |

Promo video (download): [English](https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Promo_EN.mp4) · [Turkish](https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Tanitim_TR.mp4)

## Resource usage

| | RAM | CPU |
|---|---|---|
| In the tray | 55–70 MB | 0.1–0.2% |
| Window open | about 65 MB | 0.2–0.3% |

Measured on the test laptop (Ryzen 7 7840HS, Windows 11) with version 1.0.0, plugged in, no game running. RAM is the value Task Manager shows, CPU is the share of the whole processor. The numbers may differ on your laptop, during games and with the AI mode on.

## About

NEXUS grew out of frustration with how slow and limited OMEN Gaming Hub was, and was developed on a single HP Victus 16. Fan speeds, thermal modes, Ryzen wattage limits, GPU power and battery behaviour were tuned with measurements on that laptop.

On another model or BIOS version some features may be disabled or limited. On non-HP laptops fans and GPU power are not controlled; do not overclock there.

### Test laptop

| | |
|---|---|
| Model | HP Victus 16-s0xxx (Victus by HP Gaming Laptop 16) |
| Board | HP 8BD4 |
| BIOS | Insyde F.31 (2025-11-20) |
| CPU | AMD Ryzen 7 7840HS (Phoenix, 8 cores / 16 threads) |
| GPU | NVIDIA GeForce RTX 4070 Laptop · AMD Radeon 780M |
| Memory | 32 GB DDR5-5600 |
| Windows | Windows 11 Pro |

### Roadmap

- [x] HP Victus 16-s0xxx (Ryzen 7 7840HS + RTX 4070): full support
- [ ] Other HP Victus 15 / 16 models (AMD and Intel): experimental support added, needs testing on real devices
- [ ] HP OMEN models: experimental support added, needs testing on real devices
- [ ] Automatic compatibility for other BIOS versions: planned

## Install

1. Download [NEXUS_Kurulum.exe](https://github.com/ahmetexe2026/nexus/releases/latest/download/NEXUS_Kurulum.exe) (31 MB) and run it.
2. The installer is not code-signed, so Windows SmartScreen will warn you. Choose **More info → Run anyway** if you want to continue. You can check the file first:

   ```powershell
   Get-FileHash .\NEXUS_Kurulum.exe -Algorithm SHA256
   ```

   SHA-256 of 1.0.0: `4C97631721E0A1A1092D0AFFB249DB90F218077D583E3C470CBE0D0EFC7886F4`

   Not sure about the file? See the [VirusTotal report](https://www.virustotal.com/gui/file/4c97631721e0a1a1092d0affb249db90f218077d583e3c470cbe0d0efc7886f4): 0 of 70 engines flagged it on 31 December 2026.
3. Pick your language (22 setup languages). Setup recognises your CPU, model and GPU and shows what will work.
4. Choose the components: PawnIO driver, language packs, theme images, start with Windows, OMEN key. It installs to `C:\Program Files\NEXUS`.

**You don't need to download anything else.** Themes, languages and the PawnIO driver are inside the installer. Keyboard lighting and fans work through the HP BIOS, so OMEN Gaming Hub is not needed.

## Requirements

| | |
|---|---|
| Windows | Windows 10 / 11, 64-bit, administrator rights |
| Fans, thermal mode, keyboard light | HP Victus or OMEN |
| CPU wattage limits | AMD Ryzen 7040 / 8040 (Phoenix, Hawk Point) |
| GPU power and overclock | NVIDIA RTX; basic features on other GPUs |
| .NET Framework 4.8 | Built into Windows 11 and up-to-date Windows 10 |
| Disk | 35 MB |

On other laptops, power plans, cleanup, game mode, network and monitoring work.

## Good to know

- **Privacy:** no account, ads or usage tracking. NEXUS connects to 1.1.1.1 and 8.8.8.8 to measure ping. In languages other than Turkish and English, texts without a translation are sent to Google Translate, which may include program names shown in lists.
- **Games:** NEXUS does not touch game files or memory and has no key or mouse macros. Nobody can guarantee how an anti-cheat behaves.
- **Overclocking and Maximum mode** are at your own risk. Maximum raises the CPU power limit above HP's default and was tuned only on the test laptop.

## How it works

- **Fans and modes:** NEXUS sends commands to HP's own BIOS interface (WMI). It reads the board code and picks the command that model understands.
- **CPU power:** it talks to the Ryzen power controller (SMU) through the PawnIO driver.
- **Graphics card:** it uses NVIDIA's NVAPI and NVML. MSI Afterburner is not needed.
- **AI:** it is not an online AI service. Rules that watch load, temperature and games, and learn your app habits, run on your PC.

| Built with | |
|---|---|
| Language | C# · .NET Framework 4.8 (64-bit) |
| Interface | Windows Forms; buttons, gauges and charts are drawn in code |
| Code | About 45,000 lines in 134 files |
| Installer | Inno Setup 6 (Pascal Script), 22 languages |
| Size | 31 MB download |

## FAQ

<details>
<summary><b>Windows warns about an unknown publisher. Is it safe?</b></summary>

The installer is not code-signed, so SmartScreen warns. On VirusTotal 0 of 70 engines flagged it ([report](https://www.virustotal.com/gui/file/4c97631721e0a1a1092d0affb249db90f218077d583e3c470cbe0d0efc7886f4), 31 December 2026). Compare the SHA-256 value above with your file before you run it. You can also read the source code here.

</details>

<details>
<summary><b>Can it harm the BIOS or CPU?</b></summary>

NEXUS uses HP's own BIOS interface and does not write a new BIOS. The CPU temperature limit is 100°C at most, and wattage is capped in every mode except Maximum, which raises the limit above HP's default and was tuned only on the test laptop. As with any tool that changes power, fans and clocks, you use it at your own risk.

</details>

<details>
<summary><b>Does it work alongside OMEN Gaming Hub?</b></summary>

Yes, but both will try to control the same fans. NEXUS covers fans, modes, GPU, keyboard light and the OMEN key on its own. You can remove the OMEN components from the Optimization page.

</details>

<details>
<summary><b>Will it mess up my settings? Can I undo it?</b></summary>

Your current settings are backed up on first install. <b>Undo everything</b> on the Settings page puts back what NEXUS changed. Deleted temporary files and removed OMEN apps do not come back.

</details>

<details>
<summary><b>Does uninstalling leave anything behind?</b></summary>

Your system settings are restored first, then the power plans, startup task and program files are removed. You are asked whether to delete your NEXUS settings and game history (`%APPDATA%\NEXUS`). The PawnIO driver is removed too if NEXUS installed it.

</details>

<details>
<summary><b>Can it get me banned in games?</b></summary>

NEXUS does not touch game files or memory and has no key or mouse macros; it reads FPS from Windows' own measurements. Still, nobody can guarantee how an anti-cheat behaves. If you run into trouble, close NEXUS before playing.

</details>

<details>
<summary><b>Task Manager stays at the base clock (for example 3.80 GHz). Is my CPU stuck?</b></summary>

Most likely not. Since the November 2026 updates (KB5132057 and later) Windows 11 has a [bug confirmed by Microsoft](https://learn.microsoft.com/en-us/windows/release-health/status-windows-11-25h2): Task Manager can keep showing the base speed. On the test laptop it showed 3.80 GHz while the CPU was running at 4.0–4.6 GHz. The Dashboard in NEXUS shows the real speed. In Quiet and Balanced turbo is off on purpose, so there the CPU does not go above its base speed.

</details>

<details>
<summary><b>Does it work on non-HP laptops?</b></summary>

Power plans, cleanup, game mode, network and monitoring work. Fans, keyboard light and GPU power mode exist only on HP Victus and OMEN. Mac and Linux are not supported.

</details>

<details>
<summary><b>Does it update itself?</b></summary>

No. Download the new version here and install it over the old one; your settings are kept.

</details>

## Reporting a problem

Open an [issue](https://github.com/ahmetexe2026/nexus/issues) with your laptop model. For fan problems, add the report that **Fan test & report** saves to your desktop. Issues are public, so read the report before you post it.

## Building from source (developers only)

If you only want to use NEXUS, skip this section and use the installer above.

You need the .NET SDK 10 or newer and, for the installer, Inno Setup 6.

```powershell
# build\NEXUS.exe
powershell -ExecutionPolicy Bypass -File build.ps1
# also installer\Output\NEXUS_Kurulum.exe
powershell -ExecutionPolicy Bypass -File build.ps1 -Kurulum
```

The installer contains everything, but two things are not in the source code here:

- **Character theme images** (`assets/anime`): they belong to their artists and are not covered by the license. Without them those themes have no picture.
- **PawnIO_setup.exe**: get it from [pawnio.eu](https://pawnio.eu) and put it in `installer\` before you build the installer.

Code comments and most names are in Turkish.

## License

Copyright (c) 2026 ahmetexe2026. NEXUS was designed and made by ahmetexe2026.

The source code is public under the [PolyForm Noncommercial License 1.0.0](LICENSE.md). In short:

- You may use, study, change and share it for noncommercial purposes.
- You may **not sell it** or use it commercially.
- Every copy you share must include the license and its `Required Notice` lines, which name the author.
- It comes with no warranty.

The short version is only a summary; the license text is what counts. Third-party parts keep their own licenses, see [THIRD-PARTY.md](THIRD-PARTY.md).

## Official downloads

- The only official downloads are on this repository's [Releases](https://github.com/ahmetexe2026/nexus/releases) page. Compare the SHA-256 value before you run the file.
- ahmetexe2026 did not make, check or approve copies from anywhere else and is not responsible for them.
- The license gives no right to use the NEXUS name or logo. If you share a modified version, give it another name and logo and say that you changed it.

## Credits

Built with C# (.NET Framework 4.8, Windows Forms) and Inno Setup. Uses the PawnIO driver. Model information comes from the Linux hp-wmi driver and OmenCore (MIT).

HP, OMEN, Victus, AMD, Ryzen and NVIDIA are trademarks of their owners. NEXUS is not affiliated with these companies.
