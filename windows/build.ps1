$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$scriptDirectory = Split-Path -Parent $MyInvocation.MyCommand.Path
$repositoryRoot = Split-Path -Parent $scriptDirectory
$buildDirectory = Join-Path $scriptDirectory 'build'
$payloadDirectory = Join-Path $buildDirectory 'payload'
$gameDirectory = Join-Path $payloadDirectory 'Game'
$distributionDirectory = Join-Path $scriptDirectory 'dist'
$webView2Version = '1.0.4402.50'
$threeVersion = '0.160.0'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (!(Test-Path $csc)) {
    throw '.NET Framework 4.x C# compiler was not found. Run this build on Windows with .NET Framework developer tools installed.'
}

New-Item -ItemType Directory -Force -Path $buildDirectory, $payloadDirectory, $gameDirectory, $distributionDirectory | Out-Null

$packagePath = Join-Path $buildDirectory "Microsoft.Web.WebView2.$webView2Version.nupkg"
$packageZipPath = Join-Path $buildDirectory "Microsoft.Web.WebView2.$webView2Version.zip"
$packageDirectory = Join-Path $buildDirectory "webview2-$webView2Version"
$packageUrl = "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$webView2Version/microsoft.web.webview2.$webView2Version.nupkg"
Invoke-WebRequest -Uri $packageUrl -OutFile $packagePath -UseBasicParsing
Copy-Item -LiteralPath $packagePath -Destination $packageZipPath -Force
if (Test-Path $packageDirectory) {
    Remove-Item -LiteralPath $packageDirectory -Recurse -Force
}
Expand-Archive -LiteralPath $packageZipPath -DestinationPath $packageDirectory

$webViewCore = Join-Path $packageDirectory 'lib\net462\Microsoft.Web.WebView2.Core.dll'
$webViewForms = Join-Path $packageDirectory 'lib\net462\Microsoft.Web.WebView2.WinForms.dll'
$webViewLoader = Join-Path $packageDirectory 'runtimes\win-x64\native\WebView2Loader.dll'
foreach ($dependency in @($webViewCore, $webViewForms, $webViewLoader)) {
    if (!(Test-Path $dependency)) {
        throw "WebView2 dependency is missing: $dependency"
    }
}
Copy-Item -LiteralPath $webViewCore -Destination $payloadDirectory -Force
Copy-Item -LiteralPath $webViewForms -Destination $payloadDirectory -Force
Copy-Item -LiteralPath $webViewLoader -Destination $payloadDirectory -Force

$threePath = Join-Path $gameDirectory 'three.module.js'
$threeUrl = "https://cdn.jsdelivr.net/npm/three@$threeVersion/build/three.module.js"
Invoke-WebRequest -Uri $threeUrl -OutFile $threePath -UseBasicParsing
$threeLicenseUrl = 'https://raw.githubusercontent.com/mrdoob/three.js/r160/LICENSE'
$threeLicensePath = Join-Path $buildDirectory 'three-LICENSE.txt'
Invoke-WebRequest -Uri $threeLicenseUrl -OutFile $threeLicensePath -UseBasicParsing

$sourceHtml = [System.IO.File]::ReadAllText((Join-Path $repositoryRoot 'index.html'), [System.Text.Encoding]::UTF8)
$cdnImport = "https://cdn.jsdelivr.net/npm/three@$threeVersion/build/three.module.js"
if (!$sourceHtml.Contains($cdnImport)) {
    throw "The game no longer imports the pinned Three.js $threeVersion module. Update the Windows packaging script."
}
$localHtml = $sourceHtml.Replace($cdnImport, './three.module.js')
$utf8WithoutBom = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText((Join-Path $gameDirectory 'index.html'), $localHtml, $utf8WithoutBom)
Copy-Item -LiteralPath (Join-Path $repositoryRoot 'favicon.svg') -Destination $gameDirectory -Force

$webViewLicensePath = Join-Path $packageDirectory 'LICENSE.txt'
$licenseNotes = @"
Yaprak Sarma Savunmasi Windows app bundles the following third-party components.

Three.js $threeVersion
Copyright (c) 2010-2023 Three.js Authors
License: MIT
The full license text follows.

"@
$licenseNotes += [System.IO.File]::ReadAllText($threeLicensePath)
$licenseNotes += "`r`n`r`nMicrosoft.Web.WebView2 $webView2Version`r`nLicense: full package license text follows.`r`n`r`n"
$licenseNotes += [System.IO.File]::ReadAllText($webViewLicensePath)
$licenseNotes += "`r`n`r`nMicrosoft Edge WebView2 Evergreen Bootstrapper`r`nDownloaded from Microsoft's official distribution link and installed under Microsoft's license.`r`n"
[System.IO.File]::WriteAllText((Join-Path $payloadDirectory 'THIRD-PARTY-NOTICES.txt'), $licenseNotes, $utf8WithoutBom)

$runtimeBootstrapper = Join-Path $payloadDirectory 'MicrosoftEdgeWebView2Setup.exe'
Invoke-WebRequest -Uri 'https://go.microsoft.com/fwlink/p/?LinkId=2124703' -OutFile $runtimeBootstrapper -UseBasicParsing

Add-Type -ReferencedAssemblies 'System.Drawing.dll' -TypeDefinition @'
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class GameIconBuilder
{
    public static void Create(string filePath)
    {
        using (Bitmap bitmap = new Bitmap(256, 256, PixelFormat.Format32bppArgb))
        using (Graphics graphics = Graphics.FromImage(bitmap))
        using (MemoryStream png = new MemoryStream())
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);
            using (GraphicsPath rounded = new GraphicsPath())
            {
                rounded.AddArc(0, 0, 256, 256, 180, 90);
                rounded.AddArc(0, 0, 256, 256, 270, 90);
                rounded.AddArc(0, 0, 256, 256, 0, 90);
                rounded.AddArc(0, 0, 256, 256, 90, 90);
                rounded.CloseFigure();
                using (SolidBrush background = new SolidBrush(Color.FromArgb(23, 36, 29)))
                    graphics.FillPath(background, rounded);
            }

            using (GraphicsPath leaf = new GraphicsPath())
            {
                leaf.AddBezier(128, 207, 48, 180, 43, 76, 128, 43);
                leaf.AddBezier(128, 43, 213, 76, 208, 180, 128, 207);
                leaf.CloseFigure();
                using (SolidBrush leafColor = new SolidBrush(Color.FromArgb(178, 216, 120)))
                    graphics.FillPath(leafColor, leaf);
            }

            using (Pen vein = new Pen(Color.FromArgb(48, 69, 42), 8))
            {
                vein.StartCap = LineCap.Round;
                vein.EndCap = LineCap.Round;
                graphics.DrawLine(vein, 128, 189, 128, 70);
                graphics.DrawLine(vein, 128, 144, 91, 109);
                graphics.DrawLine(vein, 128, 144, 165, 109);
            }

            bitmap.Save(png, ImageFormat.Png);
            byte[] pngBytes = png.ToArray();
            using (FileStream stream = File.Create(filePath))
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write((ushort)0);
                writer.Write((ushort)1);
                writer.Write((ushort)1);
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((ushort)1);
                writer.Write((ushort)32);
                writer.Write(pngBytes.Length);
                writer.Write(22);
                writer.Write(pngBytes);
            }
        }
    }
}
'@

$iconPath = Join-Path $buildDirectory 'YaprakSarma.ico'
[GameIconBuilder]::Create($iconPath)

$appPath = Join-Path $payloadDirectory 'YaprakSarma.exe'
$appArguments = @(
    '/nologo',
    '/target:winexe',
    '/platform:x64',
    '/reference:System.Windows.Forms.dll',
    '/reference:System.Drawing.dll',
    "/win32icon:$iconPath",
    "/reference:$webViewCore",
    "/reference:$webViewForms",
    "/out:$appPath",
    (Join-Path $scriptDirectory 'YaprakSarmaApp.cs')
)
& $csc $appArguments
if ($LASTEXITCODE -ne 0) {
    throw 'Windows game app compilation failed.'
}

$installerPath = Join-Path $distributionDirectory 'YaprakSarmaKur.exe'
$resources = @(
    "YaprakSarma.exe=$appPath",
    "Microsoft.Web.WebView2.Core.dll=$(Join-Path $payloadDirectory 'Microsoft.Web.WebView2.Core.dll')",
    "Microsoft.Web.WebView2.WinForms.dll=$(Join-Path $payloadDirectory 'Microsoft.Web.WebView2.WinForms.dll')",
    "WebView2Loader.dll=$(Join-Path $payloadDirectory 'WebView2Loader.dll')",
    "THIRD-PARTY-NOTICES.txt=$(Join-Path $payloadDirectory 'THIRD-PARTY-NOTICES.txt')",
    "MicrosoftEdgeWebView2Setup.exe=$runtimeBootstrapper",
    "Game.index.html=$(Join-Path $gameDirectory 'index.html')",
    "Game.three.module.js=$threePath",
    "Game.favicon.svg=$(Join-Path $gameDirectory 'favicon.svg')"
)
$installerArguments = @(
    '/nologo',
    '/target:winexe',
    '/platform:x64',
    "/win32icon:$iconPath",
    '/reference:System.Windows.Forms.dll',
    '/reference:System.Drawing.dll',
    "/out:$installerPath"
)
foreach ($resource in $resources) {
    $separator = $resource.IndexOf('=')
    $resourceName = $resource.Substring(0, $separator)
    $resourcePath = $resource.Substring($separator + 1)
    $installerArguments += "/resource:$resourcePath,$resourceName"
}
$installerArguments += (Join-Path $scriptDirectory 'YaprakSarmaInstaller.cs')
& $csc $installerArguments
if ($LASTEXITCODE -ne 0) {
    throw 'Windows installer compilation failed.'
}

$hash = Get-FileHash -LiteralPath $installerPath -Algorithm SHA256
$installer = Get-Item -LiteralPath $installerPath
Write-Output "Installer: $($installer.FullName)"
Write-Output "Size: $($installer.Length) bytes"
Write-Output "SHA-256: $($hash.Hash)"
