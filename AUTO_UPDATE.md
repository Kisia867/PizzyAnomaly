# Pizzy Anomaly — automatic updates

The Windows game checks this file on every launch:

`https://raw.githubusercontent.com/Kisia867/PizzyAnomaly/main/latest.json`

The manifest contains a semantic version, a GitHub Release asset URL, and the SHA-256 checksum. The game only accepts HTTPS downloads from this repository's GitHub Releases and verifies SHA-256 before installation.

## Initial Windows package

The first package is built from Unity 6000.3.30f1 and is named `PizzyAnomaly-Windows.zip`. Its archive root must contain `Pizzy Anomaly.exe` and `Pizzy Anomaly_Data/`.

Create a GitHub Release tagged `v0.1.0`, title `Pizzy Anomaly 0.1.0`, and upload the exact `PizzyAnomaly-Windows.zip` built for this version. The checksum in `latest.json` is for that archive; do not re-compress or modify it after hashing.

## Publishing a later update

1. Build the Windows x64 game in Unity.
2. Increase `PlayerSettings.bundleVersion` in `Assets/Editor/PizzyBuild.cs` (for example, 0.1.1).
3. Zip the complete contents of the build folder. Keep the EXE and its `_Data` folder at the archive root.
4. Calculate SHA-256 for the ZIP.
5. Create a GitHub Release with the matching tag (for example `v0.1.1`) and upload the ZIP as `PizzyAnomaly-Windows.zip`.
6. Update `latest.json` with the new version, the fixed release download URL, and the ZIP's SHA-256.

On the next launch, an older game shows the centered five-second update notice, closes, downloads and verifies the package, installs it, and launches the updated game. If download or verification fails, the existing game files are left in place and the game is reopened.
