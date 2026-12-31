using UnityEditor;
using UnityEngine;

namespace UnityCameraPathKit.Editor
{
    public class CameraPathExporterWindow : EditorWindow
    {
        private CameraPathAuthoring _targetPath;
        private bool _sampleSpline = true;
        private float _sampleRateHz = 30f;
        private bool _prettyPrint = true;

        [MenuItem("Tools/Camera Path Kit/JSON Exporter")]
        public static void Open()
        {
            GetWindow<CameraPathExporterWindow>("Camera Path Exporter");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Unity Camera Path Kit — JSON Exporter", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            _targetPath = (CameraPathAuthoring)EditorGUILayout.ObjectField(
                "Camera Path",
                _targetPath,
                typeof(CameraPathAuthoring),
                true);

            _sampleSpline = EditorGUILayout.Toggle("Use Sampled Spline", _sampleSpline);
            using (new EditorGUI.DisabledScope(!_sampleSpline))
            {
                _sampleRateHz = EditorGUILayout.FloatField("Sample Rate (Hz)", Mathf.Max(1f, _sampleRateHz));
            }
            _prettyPrint = EditorGUILayout.Toggle("Pretty Print JSON", _prettyPrint);

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(_targetPath == null))
            {
                if (GUILayout.Button("Export JSON..."))
                {
                    string defaultName = string.IsNullOrWhiteSpace(_targetPath.pathName)
                        ? "camera-path"
                        : _targetPath.pathName;

                    string outputPath = EditorUtility.SaveFilePanel(
                        "Export Camera Path JSON",
                        Application.dataPath,
                        defaultName,
                        "json");

                    if (!string.IsNullOrEmpty(outputPath))
                    {
                        float rate = _sampleSpline ? _sampleRateHz : 0f;
                        CameraPathData data = _targetPath.BuildExportData(rate);
                        CameraPathJsonExporter.WriteToFile(data, outputPath, _prettyPrint);
                        Debug.Log($"[CameraPathKit] Exported '{data.pathName}' ({data.keyframes.Count} frames) to {outputPath}");
                    }
                }
            }
        }
    }
}
