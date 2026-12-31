# JSON Schema (`schemaVersion: "1.0.0"`)

## Top-Level Object (`CameraPathData`)

| Field | Type | Description |
| --- | --- | --- |
| `schemaVersion` | `string` | Semantic version of the exported schema (currently `"1.0.0"`). |
| `pathName` | `string` | Logical name of the camera path. |
| `coordinateSystem` | `string` | Coordinate convention (default `"Unity_LeftHanded_YUp"`). |
| `interpolation` | `string` | `"CatmullRom"` or `"Linear"`. |
| `sampleRateHz` | `number` | Sampling frequency used during export (`0` means raw keyframes only). |
| `duration` | `number` | Total span in seconds (`last.time - first.time`). |
| `keyframes` | `CameraKeyframe[]` | Ordered list of camera frames. |

## Keyframe Object (`CameraKeyframe`)

| Field | Type | Description |
| --- | --- | --- |
| `time` | `number` | Timestamp in seconds. |
| `position` | `{ x, y, z }` | World-space camera position in Unity units (meters). |
| `rotation` | `{ x, y, z, w }` | Normalized camera orientation quaternion. |
| `fieldOfView` | `number` | Vertical field of view in degrees. |

See [../samples/example-camera-path.json](../samples/example-camera-path.json) for a concrete payload.
