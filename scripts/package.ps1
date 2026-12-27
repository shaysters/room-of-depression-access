# Builds the mod and packs it, with BepInEx, into dist\RoomOfDepressionAccess.zip. Extracting the zip into the game folder installs it.
# The csproj finds the game in dev-local\game; for another copy (one that BepInEx has started once) use -GameDir.
# -InstallTo "game folder" also copies the same files into a copy of the game.
param([string]$InstallTo, [string]$GameDir)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot; $out = "$root\dist\full"
if (-not (Test-Path "$root\vendor\bepinex\winhttp.dll")) { throw 'Extract BepInEx-Unity.IL2CPP-win-x64 6.0.0-be.794 into vendor\bepinex first (see DEVELOPING.md).' }
if ($InstallTo -and -not (Test-Path "$InstallTo\GameAssembly.dll")) { throw "No game in $InstallTo" }
foreach ($d in $out, "$root\dist\build") { if (Test-Path $d) { Remove-Item $d -Recurse -Force } }
New-Item -ItemType Directory -Force "$out\BepInEx\plugins\RoomOfDepressionAccess", "$out\BepInEx\config" | Out-Null
$more = @(); if ($GameDir) { $more += "-p:GameDir=$GameDir" }
Push-Location "$root\src"
dotnet build -c Release -v q -nologo -p:DevTools=false -p:SkipDeploy=true -p:OutputPath=..\dist\build\ -p:IntermediateOutputPath=..\dist\obj\ @more
$failed = $LASTEXITCODE
Pop-Location
if ($failed) { throw 'The build failed.' }
$mod = "$out\BepInEx\plugins\RoomOfDepressionAccess"
Copy-Item "$root\vendor\bepinex\*" $out -Recurse -Force
Remove-Item "$out\changelog.txt"   # BepInEx's own list of changes; it would look like the mod's
Copy-Item "$root\dist\build\*" $mod -Recurse -Force
New-Item -ItemType Directory -Force "$mod\BepInEx-licenses" | Out-Null
Copy-Item "$root\lib\loader_licenses\*" "$mod\BepInEx-licenses"
# BepInEx opens a console window next to the game by default; a screen reader user would keep landing in it.
[IO.File]::WriteAllText("$out\BepInEx\config\BepInEx.cfg", "[Logging.Console]`r`n`r`nEnabled = false`r`n")
Copy-Item "$root\README.md" "$out\RoomOfDepressionAccess-README.md"; Copy-Item "$root\CHANGELOG.md" "$out\RoomOfDepressionAccess-CHANGELOG.md"
# Nothing of the test tools or of this PC may be in the build.
$dll = [IO.File]::ReadAllText("$mod\RoomOfDepressionAccess.dll", [Text.Encoding]::GetEncoding(28591))
foreach ($bad in 'rod-test', $env:USERNAME, $env:USERPROFILE) { foreach ($t in $bad, ($bad.ToCharArray() -join "`0")) { if ($dll.Contains($t)) { throw "The build contains '$bad'." } } }
$zip = "$root\dist\RoomOfDepressionAccess.zip"; if (Test-Path $zip) { Remove-Item $zip }
# Forward slashes in the zip (Compress-Archive writes backslashes).
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$a = [IO.Compression.ZipFile]::Open($zip, 'Create')
try { foreach ($f in Get-ChildItem $out -Recurse -File -Force) { [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($a, $f.FullName, $f.FullName.Substring($out.Length + 1).Replace('\', '/')) | Out-Null } } finally { $a.Dispose() }
"Packed: $zip"
if ($InstallTo) { Copy-Item "$out\*" $InstallTo -Recurse -Force; "Installed in $InstallTo" }
