![Murarecomp](assets/banner.png)

# Murarecomp

[Français](README.fr.md) · [Build guide](BUILD.md) · [RecompLauncher manifest](recomplauncher.json)

Murarecomp adapts [wii-recomp](https://github.com/Zontex/wii-recomp) to *Muramasa: The Demon Blade* on Windows x64. It compiles your European Wii disc image locally on first use and reuses the result on subsequent launches.

**0.1.0 preview** · Source available. Windows packaging and RecompLauncher catalog submission are in progress. No game files are included.

## Getting started

You need a Vulkan driver, an x86-64-v3 CPU, at least 5 GB of free space and your own European disc image (RSFP99). French is the default game language. RVZ has been tested. ISO, GCZ and single-file WBFS support is experimental.

1. [Build the Windows folder](BUILD.md) or open your extracted test folder.
2. Open PowerShell in that folder and run the commands below, replacing the example path with your own RVZ path.
3. On later launches, open `wii-recomp.exe` directly.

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
| Quit | Hold both stick buttons for two seconds outside save operations. |

With RecompLauncher developer tools enabled, add the folder containing the executable and manifest as a local build. The manifest exposes resolution, screen mode, presentation timing and button prompts.

## Test status

The European RVZ was compiled locally. Desktop and Big Picture startup were tested via the command line. The manifest passes the 0.95 beta 2 schema and the newer schema used in development. Full launcher setup, physical controller coverage and the animated Examine prompt still need in-game verification.

To report a bug, include your GPU, driver, scale, controller and steps to reproduce it. Please leave disc images, saves and personal paths out of reports.

## Credits

Based on [wii-recomp](https://github.com/Zontex/wii-recomp). See [GPL-3.0-or-later](LICENSE) and [third-party credits](CREDITS.md). This independent project is unaffiliated with the original publishers. AI tools assisted with code, documentation and original project artwork.
