# Face SDK .NET MAUI demo (Android + iOS only)

Uses published NuGet **Identixia.FaceSdk** `1.3.0-beta.7` from GitHub Packages (no local ProjectReference).

Targets: `net8.0-android`, `net8.0-ios` only.

## Prerequisites

| Platform | Requirements |
| --- | --- |
| Both | .NET 8 SDK + MAUI workload |
| Android | Android SDK, JDK 17, `minSdk 24`, GitHub Packages for **NuGet** and engine AAR |
| iOS | **macOS** + Xcode 15+, **physical arm64** |

### Authenticate NuGet (binder)

```bash
dotnet nuget add source https://nuget.pkg.github.com/identixia-IDV/index.json \
  --name identixia-github \
  --username YOUR_GITHUB_USER \
  --password ghp_… \
  --store-password-in-clear-text
```

PAT needs `read:packages`. `NuGet.config` already lists this source.

### Android engine AAR

.NET cannot pull authenticated GitHub Maven artifacts, so download the engine once:

```bash
# uses GPR_USER/GPR_KEY or ~/.gradle/gradle.properties gpr.user / gpr.key
bash scripts/fetch-android-engine.sh
```

This writes `Platforms/Android/libs/facesdk-engine-1.3.0.aar` (gitignored). The csproj packs it when present.

### iOS engine

SPM `https://github.com/identixia-IDV/facesdk-ios.git` **1.3.0** → **IdentixiaFaceEngine**.

### License

Uses the same ids and evaluation keys as the native demos:

- Android application id: `com.identixia.facefullsdk`
- iOS bundle id: `com.identixia.facefullsdk.app`

Keys are in `MauiProgram.cs` (override in **Settings** if needed).

## Restore + run — Android

```bash
cd face-recognition-liveness-sdk-dotnet-maui
bash scripts/fetch-android-engine.sh
dotnet restore
adb uninstall com.identixia.facefullsdk   # if another demo shares this id
dotnet build -f net8.0-android -t:Install
# or: dotnet build -t:Run -f net8.0-android
```

## Run — iOS (Mac only)

```bash
dotnet build -t:Run -f net8.0-ios -p:RuntimeIdentifier=ios-arm64
```

## Notes

- Android application id: `com.identixia.facefullsdk` · iOS bundle id: `com.identixia.facefullsdk.app`
- AndroidX Collection `1.4.0.1` is pinned to avoid D8 duplicate-class errors with MAUI 8.
