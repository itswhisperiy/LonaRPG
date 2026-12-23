# LonaRPG on Xbox (UWP WebView wrapper)

Wraps an RPG Maker MV deployed web build (a folder named `www` containing
`index.html`, plus `js/`, `data/`, `img/`, `audio/`) in a UWP WebView so it
runs on Xbox Series X|S (and Xbox One) in Developer Mode.

## One-time setup

1. On the console: install the **Dev Mode Activation** app from the Store,
   sign in with the Microsoft account you registered, and switch the console
   into Developer Mode. (Activation requires a (free) Dev Mode registration /
   Dev Center account; historically a one-time $19 fee for individual Dev
   Center accounts.)
2. On a Windows PC: install **Visual Studio 2022** with the
   **Universal Windows Platform development** workload (includes the Windows SDK).

## Prepare the game files

You need the game's *deployed web build*:

- If your purchased copy ships a folder with `index.html` + `js/` + `data/`
  + `img/` + `audio/` (this is what an RPG Maker MV "Deployment → Web Browsers"
  output looks like), just rename that folder to `www` and put it in the
  project root next to `LonaRPG.csproj`.
- If you only have the RPG Maker MV editor project, open it in RPG Maker MV
  and use **Deployment → Web Browsers**, then copy the resulting folder in as
  `www`.

The `.csproj` already includes a wildcard (`<Content Include="www\**" />`),
so you do NOT have to add thousands of files in Visual Studio — just copy
the folder onto disk and build.

## Build and deploy

### Fastest way (no package needed)
1. On the console, open **Dev Home → Remote Access Settings** and enable
   Device Portal; note the URL (e.g. `https://192.168.1.50:11443`).
2. In Visual Studio: select **x64** configuration, and as the debug target
   choose **Remote Machine** → enter the console IP. Press F5.
   (You may need to pair using the PIN shown in Dev Home.)

### Or build an .appx and sideload
1. In Visual Studio: right-click project → **Publish** → **Create App
   Packages** → **Sideloading** → let it generate a temporary certificate
   (note where it saves the `.cer` / `.pfx`).
2. Open the console's Device Portal in a browser
   (`https://<console-ip>:11443`, accept the HTTPS warning, sign in with the
   Dev Home username/password you set).
3. Go to **My games & apps → Add**, choose the generated `.appx` and the
   matching `.cer` certificate, then install. LonaRPG appears under Dev Home.

## Notes

- Mouse cursor is forced on (`ApplicationRequiresPointerMode.Auto`).
- The game renders at its native RPG Maker MV resolution (816x624) and is
  centered/letterboxed — that is normal.
- Encrypted RPG Maker MV assets (`.rpgmvp/.rpgmvm/.rpgmvo`) are handled by
  the engine itself and work fine.
- Audio may stay silent until the first click/key press; that is normal
  web-view autoplay policy behavior.
- This is for running your own purchased copy privately. Do not redistribute
  the package or the game files.
