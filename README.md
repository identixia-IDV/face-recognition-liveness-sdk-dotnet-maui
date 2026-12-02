# Face SDK .NET MAUI demo (Android + iOS only)

MAUI sample for **Identixia.FaceSdk** `1.3.0-beta.4`. Target frameworks are **only**:

- `net8.0-android`
- `net8.0-ios`

No Windows, Mac Catalyst, or Tizen hosts.

```xml
<PackageReference Include="Identixia.FaceSdk" Version="1.3.0-beta.4" />
```

## Prerequisites

| Platform | Requirements |
| --- | --- |
| Both | .NET 8 SDK + MAUI workload (`dotnet workload install maui`) |
| Android | Android SDK, JDK 17, `minSdk 24`, GitHub Packages for Maven **and** NuGet |
| iOS | macOS + Xcode 15+, pairing to a Mac if developing on Windows, **physical arm64** |

### NuGet (binder)

`NuGet.config` points at `https://nuget.pkg.github.com/identixia-IDV/index.json`. Authenticate with a PAT that has `read:packages` (env `NUGET_AUTH_TOKEN` / `dotnet nuget add source` credentials).

### Maven (Android engine)

```properties
# ~/.gradle/gradle.properties
gpr.user=YOUR_GITHUB_USER
gpr.key=ghp_…   # read:packages
```

The NuGet package embeds the MAUI Android bridge AAR; `facesdk-engine` still resolves from GitHub Packages at build/runtime as documented by the binder.

### iOS engine

In the MAUI iOS app / Xcode:

1. Add SPM `https://github.com/identixia-IDV/facesdk-ios.git` **1.3.0**
2. Product: **IdentixiaFaceEngine**
3. Follow the binder README for the ObjC-visible Swift helper if you need full iOS parity

### License

Replace `MauiProgram.DemoLicensePlaceholder` or use **Settings**. Email the machine code to [contact@identixia.com](mailto:contact@identixia.com).

## Restore

```bash
cd face-recognition-liveness-sdk-dotnet-maui
dotnet restore
```

## Run — Android

```bash
dotnet build -t:Run -f net8.0-android
# or open FaceSdkDemo.csproj in Visual Studio / Rider and deploy to a device/emulator (API 24+)
```

## Run — iOS

On a Mac (or paired Mac):

```bash
dotnet build -t:Run -f net8.0-ios -p:RuntimeIdentifier=ios-arm64
```

Use a **physical arm64** device. Simulator is not supported for Face SDK.

## Notes

- `Platforms/Android` and `Platforms/iOS` include camera / photo-library permissions.
- Startup calls `IdentixiaFaceSdk.InitializeAsync` with the demo placeholder; Overview / Settings show engine status and machine code.
