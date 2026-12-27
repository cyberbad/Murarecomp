![Murarecomp](assets/banner.png)

# Murarecomp

[Français](README.fr.md) · [Build guide](BUILD.md) · [RecompLauncher manifest](recomplauncher.json)

Murarecomp adapts [wii-recomp](https://github.com/Zontex/wii-recomp) to *Muramasa: The Demon Blade* on Windows x64. It compiles your European Wii disc image locally on first use and reuses the result on subsequent launches.

**0.1.2 preview** · Source available. [Download Windows x64](https://github.com/cyberbad/Murarecomp/releases/tag/v0.1.2) or [review dependency sources](SOURCES.md). RecompLauncher listing is pending. No game files are included.

## Getting started

You need a Vulkan driver, an x86-64-v3 CPU, at least 5 GB of free space and your own European disc image (RSFP99). French is the default game language. RVZ has been tested. ISO, GCZ and single-file WBFS support is experimental.

1. [Build the Windows folder](BUILD.md) or extract the Windows release ZIP into a writable folder.
2. Open **Murarecomp.exe**. Click **Choisir un RVZ** or drop your European RVZ into the window. Wait for **Jeu prêt**.
3. Choose your settings and press **Jouer**. The French launcher returns when you close the game. It uses Windows .NET Framework 4.8.

RecompLauncher uses `wii-recomp.exe` directly. For manual command-line setup use the following commands.

~~~powershell
.\wii-recomp.exe --prepare "--game=D:\Games\Muramasa.rvz"
if ($LASTEXITCODE -eq 0) { .\wii-recomp.exe --play }
~~~

Keep `recompdata` private. It contains a local disc copy, compiled game data, logs and saves.

## Controls and display

| Option | Details |
| --- | --- |
| Internal resolution | 1× to 4×, default 3×. Original sprites retain their source detail. |
| Window | F11 toggles fullscreen. Auto selects fullscreen in Big Picture. |
| Prompts | Auto, Xbox, PlayStation or original Wii |
| Confirm / Back | Xbox B / A, PlayStation Circle / Cross |
| Quit | Hold both stick buttons for five seconds outside save operations. |

With RecompLauncher developer tools enabled, add the folder containing the executable and manifest as a local build. The manifest exposes resolution, screen mode, presentation timing and button prompts.

## Test status

The European RVZ was compiled locally. Desktop and Big Picture startup were tested via the command line. The manifest passes the 0.95 beta 2 schema and the newer schema used in development. Full launcher setup, physical controller coverage and the animated Examine prompt still need in-game verification.

To report a bug, include your GPU, driver, scale, controller and steps to reproduce it. Please leave disc images, saves and personal paths out of reports.

F10 cycles through Auto, Xbox, PlayStation and Wii for the current session. Set icons to Auto for hot swapping. The window title shows the active profile.

## Credits

Based on [wii-recomp](https://github.com/Zontex/wii-recomp). See [GPL-3.0-or-later](LICENSE) and [third-party credits](CREDITS.md). This independent project is unaffiliated with the original publishers. AI tools assisted with code, documentation and original project artwork.
