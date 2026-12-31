# Unity Camera Path Kit

[![Validate Repository](https://github.com/pintumeenaji7627/unity-camera-path-kit/actions/workflows/validate.yml/badge.svg)](https://github.com/pintumeenaji7627/unity-camera-path-kit/actions/workflows/validate.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Release](https://img.shields.io/github/v/release/pintumeenaji7627/unity-camera-path-kit?label=Release)](https://github.com/pintumeenaji7627/unity-camera-path-kit/releases/tag/v0.1.0)

A lightweight, dependency-free, open-source Unity utility for authoring camera keyframes/splines and exporting deterministic JSON camera path data.

> **Scope & Assets:** Pure code and documentation only—no copyrighted assets, third-party SDKs, or proprietary dependencies.
>
> **Verification Status:** Repository files and sample JSON are validated automatically via GitHub Actions (`.github/workflows/validate.yml`). **Unity Editor compilation and runtime verification are still pending**—contributions testing against Unity 2021.3+ / Unity 6 are welcome.

## Quickstart

1. Add the package in Unity via **Window → Package Manager → + → Add package from git URL**:
   ```text
   https://github.com/pintumeenaji7627/unity-camera-path-kit.git
   ```
2. Attach `CameraPathAuthoring` to a GameObject and add ordered `CameraKeyframe` entries.
3. Open **Tools → Camera Path Kit → JSON Exporter** and click **Export JSON...**.

## Problem

When moving camera animations between Unity, external DCC tools, web viewers, or custom playback pipelines, teams often write ad-hoc exporter scripts with inconsistent coordinate, FOV, and timing schemas. **Unity Camera Path Kit** provides a minimal, modular, well-documented JSON exporter that stays easy to inspect, version-control, and extend.

## Architecture

```text
unity-camera-path-kit/
├── Runtime/
│   ├── UnityCameraPathKit.Runtime.asmdef
│   ├── CameraPathModels.cs        # Serializable DTOs (CameraPathData, CameraKeyframe, Vec3/Quat)
│   ├── CameraPathSampler.cs       # Linear & Catmull-Rom sampling along ordered keyframes
│   ├── CameraPathJsonExporter.cs  # JsonUtility serialization, deserialization & file export
│   └── CameraPathAuthoring.cs     # MonoBehaviour container + Scene gizmo visualization
├── Editor/
│   ├── UnityCameraPathKit.Editor.asmdef
│   └── CameraPathExporterWindow.cs # Editor window to export paths directly to JSON
├── docs/
│   ├── architecture.md            # Module breakdown & extension points
│   └── json-schema.md             # Output JSON format & Unity coordinate conventions
├── samples/
│   └── example-camera-path.json   # Sample exported payload
├── .github/
│   ├── ISSUE_TEMPLATE/
│   │   ├── bug_report.md
│   │   └── feature_request.md
│   └── PULL_REQUEST_TEMPLATE.md
├── CHANGELOG.md
├── CODE_OF_CONDUCT.md
├── CONTRIBUTING.md
├── LICENSE
├── SECURITY.md
├── .editorconfig
├── package.json
└── README.md
```

See [docs/architecture.md](docs/architecture.md) and [docs/json-schema.md](docs/json-schema.md) for full details.

## Usage Example

### 1. Author in the Unity Editor
1. Add the `CameraPathAuthoring` component to an empty GameObject.
2. Add ordered `CameraKeyframe` entries (time, position, rotation, field of view).
3. Open **Tools → Camera Path Kit → JSON Exporter**.
4. Select your authoring object, choose sampling mode (`KeyframesOnly` or `SampledSpline`), and click **Export JSON**.

### 2. Export via C#
```csharp
using UnityCameraPathKit;
using UnityEngine;

public class ExportExample : MonoBehaviour
{
    public CameraPathAuthoring path;

    [ContextMenu("Export Camera Path JSON")]
    public void Export()
    {
        CameraPathData data = path.BuildExportData(sampleRateHz: 30f, useSplineOverride: true);
        string outputPath = System.IO.Path.Combine(Application.dataPath, "camera-path.json");
        CameraPathJsonExporter.WriteToFile(data, outputPath, prettyPrint: true);
        Debug.Log($"Exported camera path to {outputPath}");
    }
}
```

### 3. Sample Output
See [samples/example-camera-path.json](samples/example-camera-path.json):

```json
{
  "schemaVersion": "1.0.0",
  "pathName": "IntroDollyShot",
  "coordinateSystem": "Unity_LeftHanded_YUp",
  "interpolation": "CatmullRom",
  "sampleRateHz": 0.0,
  "duration": 4.0,
  "keyframes": [
    {
      "time": 0.0,
      "position": { "x": 0.0, "y": 2.0, "z": -10.0 },
      "rotation": { "x": 0.0, "y": 0.0, "z": 0.0, "w": 1.0 },
      "fieldOfView": 60.0
    }
  ]
}
```

## Roadmap

- [ ] Right-handed coordinate conversion option (e.g., for Blender / glTF / Three.js)
- [ ] Tangent-handle / cubic Bezier curve mode
- [ ] Import helper to reconstruct `CameraPathAuthoring` keyframes from JSON
- [ ] Unit tests (Unity EditMode) for sampler accuracy and JSON round-tripping
- [ ] Optional CLI/batchmode export helper for CI pipelines

## Community & License

- See [CONTRIBUTING.md](CONTRIBUTING.md) for contribution guidelines.
- See [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) for community standards.
- See [SECURITY.md](SECURITY.md) for reporting security issues.
- See [CHANGELOG.md](CHANGELOG.md) for release history.

Released under the [MIT License](LICENSE).
