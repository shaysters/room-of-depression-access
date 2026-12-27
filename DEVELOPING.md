# Developing

The game is Unity 2022.3 IL2CPP, 64-bit. The mod is a BepInEx 6 (IL2CPP) plugin in C#, with Prism for speech.

## How it's put together

- `src/Plugin.cs` starts the mod. `src/Nav.cs` finds out where the player is and passes the keys on.
- `src/Story.cs` reads the story, `src/Menus.cs` the menus, `src/Credits.cs` the credits, and `src/Settings.cs` is the mod's own settings list.
- `src/Chapters/` has the chapters' games. `Tunnel.cs` and `Corridor.cs` are the parts you walk through, `PhoneChapters.cs` the chapters on Moon's phone.
- `src/PictureTexts.cs` holds the picture descriptions, by the name of the picture.
- `src/Speech/` speaks through Prism.
- `lib/` has Prism and the licenses of everything that's in the download.

The mod plays the game's own objects from the keyboard. It doesn't contain any of the game's code or files, and none belong in this repository.

## Building

You need the .NET SDK (6 or newer) and a copy of the game.

1. Download `BepInEx-Unity.IL2CPP-win-x64` 6.0.0-be.794 from <https://builds.bepinex.dev/projects/bepinex_be> and extract it into `vendor/bepinex`.
2. Extract it into your game folder too, and start the game once. BepInEx then makes the files in `BepInEx/interop` that the build needs.
3. To build the mod and put it into that game folder:

   ```
   dotnet build src -c Release -p:GameDir="C:\path\to\Room of Depression"
   ```

4. To build the zip that players download, `dist/RoomOfDepressionAccess.zip`:

   ```
   powershell -ExecutionPolicy Bypass -File scripts\package.ps1 -GameDir "C:\path\to\Room of Depression"
   ```

## Releasing

The installer is made with [Loadstone](https://github.com/bradjrenshaw/loadstone). `loadstone-packages/` describes the game and the mod for it, and `installer/profile.json` the installer. The steps for a release are at the top of `.github/workflows/release.yml`.
