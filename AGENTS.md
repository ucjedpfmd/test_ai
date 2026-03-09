# AGENTS.md

## Cursor Cloud specific instructions

### Project Overview

This is a **Unity C# project** (Unity 2022.3.62f3c1 — Unity China variant) containing a simple UI prototype with two panels (`Panel_Main` and `Panel_Small`) and three C# scripts (`Main.cs`, `UI_Main.cs`, `UI_Small.cs`).

### Environment Setup

- **Unity Editor**: Installed at `/opt/unity/Editor/Unity` (version 2022.3.62f3c1, changeset `1623fc0bbb97`).
- **Unity Hub**: Installed via apt (`unityhub` package). Launch with `DISPLAY=:1 unityhub &` for GUI login.
- **.NET SDK 8.0**: Installed for standalone C# compilation checks.
- **Git LFS**: Pre-installed; all LFS objects are tracked. Run `git lfs pull` after cloning.
- **Xvfb**: Available for headless Unity operations (`Xvfb :99 -screen 0 1920x1080x24 &`).

### Unity License (Required for Editor Operations)

Unity Editor requires an activated license for any operation (open project, compile, build, run). Without it, only standalone C# compilation via .NET SDK is possible. The license file path is `~/.local/share/unity3d/Unity/Unity_lic.ulf`.

**Activation options:**
1. **Desktop login**: Launch Unity Hub (`DISPLAY=:1 unityhub &`), sign in, activate Personal or Pro license.
2. **Secret**: Provide `UNITY_LICENSE` secret with the ULF file content. The update script will auto-write it to the license path.
3. **Serial**: Use `UNITY_SERIAL`, `UNITY_EMAIL`, `UNITY_PASSWORD` env vars with `/opt/unity/Editor/Unity -batchmode -nographics -quit -serial $UNITY_SERIAL -username $UNITY_EMAIL -password $UNITY_PASSWORD`.

Without a license, the "hello world" verification is limited to C# compilation against Unity assemblies (see section below).

### C# Compilation (without Unity license)

You can verify C# scripts compile correctly using .NET SDK with Unity assemblies:

```bash
cat > /tmp/UnityScriptCheck.csproj << 'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.1</TargetFramework>
    <NoWarn>CS0649;CS0169</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="UnityEngine">
      <HintPath>/opt/unity/Editor/Data/Managed/UnityEngine/UnityEngine.dll</HintPath>
    </Reference>
    <Reference Include="UnityEngine.CoreModule">
      <HintPath>/opt/unity/Editor/Data/Managed/UnityEngine/UnityEngine.CoreModule.dll</HintPath>
    </Reference>
    <Reference Include="UnityEngine.UIModule">
      <HintPath>/opt/unity/Editor/Data/Managed/UnityEngine/UnityEngine.UIModule.dll</HintPath>
    </Reference>
  </ItemGroup>
  <ItemGroup>
    <Compile Include="/workspace/Assets/Main.cs" Link="Main.cs" />
    <Compile Include="/workspace/Assets/UI_Main.cs" Link="UI_Main.cs" />
    <Compile Include="/workspace/Assets/UI_Small.cs" Link="UI_Small.cs" />
  </ItemGroup>
</Project>
EOF
cd /tmp && dotnet build UnityScriptCheck.csproj
```

### Unity Batch Mode Commands

Once licensed, use these commands from the workspace root:

```bash
# Start Xvfb for headless rendering
Xvfb :99 -screen 0 1920x1080x24 &
export DISPLAY=:99

# Open project and compile scripts
/opt/unity/Editor/Unity -batchmode -nographics -quit -logFile - -projectPath /workspace

# Build Linux standalone player
/opt/unity/Editor/Unity -batchmode -nographics -quit -logFile - -projectPath /workspace \
  -buildLinux64Player /workspace/Build/game

# Run the built game
/workspace/Build/game -screen-fullscreen 0 -screen-width 1280 -screen-height 720
```

### Key Gotchas

- The Unity version `2022.3.62f3c1` is a **Unity China** variant (note the `c1` suffix). Standard Unity Hub downloads may not have this version. The editor was downloaded from `download.unitychina.cn`.
- `.asset`, `.prefab`, and `.unity` files are stored in Git LFS. Always run `git lfs pull` after checkout.
- Unity batch mode on Linux requires either a display (Xvfb) or the `-nographics` flag.
- The `ulimit -n 4096` command may be needed if Unity shows "Pipe error!" messages.
