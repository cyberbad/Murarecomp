# Murarecomp for Windows

The optional standalone multilingual WPF interface is built by build_gui.py with the Windows .NET Framework 4.8 C# compiler. Keep Strings.txt, Launcher.xaml and Launcher.cs beside that script. The Murarecomp.exe launcher accepts --data with a custom data directory. RecompLauncher calls wii-recomp.exe directly.

This is the Windows x64 Muramasa adaptation of [Zontex/wii-recomp](https://github.com/Zontex/wii-recomp). GPL-3.0-or-later. See CREDITS.md for the origins of the four free replacement font and DSP files in recomp/runtime/data. Preserve the licence notices. The setup program operates offline.

## Prepare a dependency directory

Use a clean CPython 3.12 x64 installation with its standard library and DLLs. Place the [Dolphin 2612 Windows x64](https://dolphin-emu.org/download/) distribution under deps/Dolphin-x64 with an empty portable.txt. Use [MSYS2 CLANG64](https://www.msys2.org) in deps/clang64. The packages used were clang, lld, ninja, glfw, sdl3, vulkan-headers, vulkan-loader and shaderc with their dependencies. Build in a short writable path. Use new directories for every build. Keep the dependencies outside the repository.

From the source root, with the Python interpreter above, run the following commands. The first builds the tool bundle, the second creates the native game runtime and ZIP. Neither needs a game disc.

~~~powershell
python kit.py ..\deps ..\kit
python package.py ..\kit ..\build ..\Murarecomp-Win64
~~~

Upload only the clean release ZIP as a release asset. Check the source availability and licence requirements of the exact bundled third-party binaries before redistribution. See [Dolphin sources](https://github.com/dolphin-emu/dolphin), [MSYS2 package sources](https://github.com/msys2/MINGW-packages) and [CPython](https://github.com/python/cpython).

## Local smoke test

Run inside an extracted test copy of the release. Use an absolute disc path. Compiled games, original discs, extracted files and player settings must stay local.

~~~powershell
$env:RECOMPLAUNCHER_DATA = Join-Path $PWD 'recompdata'
.\wii-recomp.exe --prepare "--game=D:\Games\Muramasa.rvz"
.\wii-recomp.exe --prepare
$env:RECOMPLAUNCHER_MODE = 'bigpicture'
.\wii-recomp.exe --play
~~~

A second preparation should report Already built. Increment VERSION in prepare.py when changing the generated title ABI, compiler or source translation. The executable loads the title from game/RSFP99.wrd. The imported console name must remain wii-recomp.exe.

The settings file is muramasa.ini. Values are scale (1 to 4), icons (auto, xbox, ps, wii), screen (auto, window, fullscreen), present (fifo, mailbox, immediate). SDL3 maps physical face-button positions. F11 toggles fullscreen. Hold both sticks for five seconds to close the game. The existing generic command line accepting a WRD remains available.

