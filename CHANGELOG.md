# Changelog

All notable changes to **Unity Camera Path Kit** are documented in this file.

## [0.1.0] - 2026-12-31

### Added
- Initial MIT-licensed UPM-compatible package scaffold (`package.json`, `.asmdef` separation for Runtime and Editor).
- `Runtime/CameraPathModels.cs`: serializable DTOs (`CameraPathData`, `CameraKeyframe`, `SerializableVector3`, `SerializableQuaternion`).
- `Runtime/CameraPathSampler.cs`: keyframe sorting, linear interpolation, and Catmull-Rom spline sampling.
- `Runtime/CameraPathJsonExporter.cs`: UTF-8 JSON serialization, deserialization, and file export via Unity's `JsonUtility`.
- `Runtime/CameraPathAuthoring.cs`: lightweight `MonoBehaviour` container with Scene gizmo preview and `BuildExportData(...)`.
- `Editor/CameraPathExporterWindow.cs`: Editor window under `Tools > Camera Path Kit > JSON Exporter`.
- Documentation (`README.md`, `CONTRIBUTING.md`, `docs/architecture.md`, `docs/json-schema.md`), sample output (`samples/example-camera-path.json`), and GitHub issue/PR templates.
