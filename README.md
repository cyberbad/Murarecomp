![Murarecomp](assets/banner.png)

# Murarecomp

[Français](README.fr.md) · [Build guide](BUILD.md) · [RecompLauncher manifest](recomplauncher.json)

Murarecomp adapts [wii-recomp](https://github.com/Zontex/wii-recomp) to *Muramasa: The Demon Blade* on Windows x64. It compiles your Wii disc image locally on first use and reuses the result on subsequent launches.

**0.1.4** · Source available. [Download for Windows](https://github.com/cyberbad/Murarecomp/releases/tag/v0.1.4) or [review dependency sources](SOURCES.md). No game files are included.

## Getting started

You need a Vulkan driver, an x86-64-v3 CPU, at least 5 GB of free space and your own Wii disc image (RSFP99, RSFE7U or RSFJ99). The launcher follows the Windows display language (EN, FR, DE, ES, IT, JA). The European game follows Windows for EN, FR, DE, ES and IT. Other languages fall back to English. Override the game language in the launcher. The US edition uses English and the Japanese edition uses Japanese. Each region has its own save directory. One build is active per data folder. Use separate --data folders to keep all three ready. RVZ has been tested. ISO, GCZ and single-file WBFS support is experimental.

1. [Build the Windows folder](BUILD.md) or extract the Windows release ZIP into a writable folder.
2. Open **Murarecomp.exe**. Click **Choose RVZ** or drop your RVZ into the window. Wait for **Ready to play**.
3. Choose your settings and press **Play**. The launcher returns when you close the game. It uses Windows .NET Framework 4.8.

RecompLauncher uses `wii-recomp.exe` directly. For manual command-line setup use the following commands.

~~~powershell
.\wii-recomp.exe --prepare "--game=D:\Games\Muramasa.rvz"
if ($LASTEXITCODE -eq 0) { .\wii-recomp.exe --play }
~~~

Keep `recompdata` private. It contains a local disc copy, compiled game data, logs and saves.

## Controls and display

| Option | Details |
| --- | --- |
| Internal resolution | 1× to 4×, default 2× on new installs. Try 1.5× with VSync if GPU usage is high. Original sprites retain their source detail. |
| Window | F11 toggles fullscreen. Auto selects fullscreen in Big Picture. |
| Prompts | Auto, Xbox, PlayStation or original Wii |
| Confirm / Back | Xbox B / A, PlayStation Circle / Cross |
| Quit | Hold both stick buttons for five seconds outside save operations. |

With RecompLauncher developer tools enabled, add the folder containing the executable and manifest as a local build. The manifest exposes resolution, screen mode, presentation timing, button prompts and European game language.

## Test status

The European, US and Japanese RVZ files compiled and booted locally. US and Japanese menu navigation and Xbox to PlayStation profile switching were tested with virtual SDL controllers. Give the game window focus and use Xbox B or PlayStation Circle to confirm. F10 only changes the artwork. Desktop and Big Picture startup were tested via the command line. The manifest passes the 0.95 beta 2 schema and the newer schema used in development. Full launcher setup, physical controller coverage and the animated Examine prompt still need in-game verification.

To report a bug, include your GPU, driver, scale, controller and steps to reproduce it. Please leave disc images, saves and personal paths out of reports.

F10 cycles through Auto, Xbox, PlayStation and Wii for the current session. Set icons to Auto for hot swapping. The window title shows the active profile.

## Credits

Based on [wii-recomp](https://github.com/Zontex/wii-recomp). See [GPL-3.0-or-later](LICENSE) and [third-party credits](CREDITS.md). This independent project is unaffiliated with the original publishers. AI tools assisted with code, documentation and original project artwork.
