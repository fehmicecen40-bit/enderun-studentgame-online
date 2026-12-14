# Windows package

`build.ps1` creates `dist\YaprakSarmaKur.exe`, a per-user Windows installer. It bundles the game, Three.js and the WebView2 managed/native libraries. The installer uses Microsoft's official Evergreen bootstrapper only if the WebView2 Runtime is missing.

## Requirements

- Windows x64
- .NET Framework 4.x C# compiler
- Internet access while building, to download pinned NuGet/jsDelivr assets and Microsoft's current WebView2 bootstrapper

Run from PowerShell:

```powershell
.\windows\build.ps1
```

The installed app runs the game from a WebView2 virtual HTTPS origin, so the browser's secure-context APIs work without a local server. Three.js is bundled locally; the game does not need a network connection after installation. WebView2 Runtime may need internet access during first install.
