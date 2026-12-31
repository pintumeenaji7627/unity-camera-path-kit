# Architecture Overview

Unity Camera Path Kit separates data modeling, math/sampling, serialization, and Editor UI into small, decoupled modules so you can adopt only the parts you need.

## Modules

| File | Responsibility |
| --- | --- |
| `Runtime/CameraPathModels.cs` | Plain `[Serializable]` data transfer objects (`CameraPathData`, `CameraKeyframe`, `SerializableVector3`, `SerializableQuaternion`). |
| `Runtime/CameraPathSampler.cs` | Stateless keyframe sorting, linear interpolation, and Catmull-Rom spline sampling. |
| `Runtime/CameraPathJsonExporter.cs` | UTF-8 JSON serialization, deserialization, and safe file output via Unity's `JsonUtility`. |
| `Runtime/CameraPathAuthoring.cs` | Minimal `MonoBehaviour` container with Scene gizmo preview and `BuildExportData(...)` helper. |
| `Editor/CameraPathExporterWindow.cs` | Editor window under `Tools > Camera Path Kit > JSON Exporter` for one-click file export. |

## Assembly Definitions

- `UnityCameraPathKit.Runtime.asmdef` — Zero external package references; safe for runtime or editor code.
- `UnityCameraPathKit.Editor.asmdef` — Editor-only platform constraint; references `UnityCameraPathKit.Runtime`.

## Extension Points

- **Custom coordinate spaces:** Add a pure transform helper before `CameraPathJsonExporter.ToJson(...)` (e.g., Unity left-handed Y-up to right-handed Y-up).
- **Additional curves:** Add Bezier or Hermite evaluators inside `CameraPathSampler`.
- **Headless export:** Call `CameraPathAuthoring.BuildExportData(...)` and `CameraPathJsonExporter.WriteToFile(...)` from a Unity `-batchmode` script.
