# Face LX .NET MAUI demo

Deployable demo — uses NuGet **Identixia.FaceSdk** `1.3.0-beta.3` from GitHub Packages (no local `ProjectReference`).

```xml
<PackageReference Include="Identixia.FaceSdk" Version="1.3.0-beta.3" />
```

Add NuGet source `https://nuget.pkg.github.com/identixia-IDV/index.json` (PAT with `read:packages`).

Android engine: Maven via bridge. iOS: add SPM `facesdk-ios` **1.3.0** (`IdentixiaFaceEngine`).

Email the machine code from **Settings** to contact@identixia.com.
