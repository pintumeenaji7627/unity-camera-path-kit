using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace UnityCameraPathKit
{
    public static class CameraPathJsonExporter
    {
        public static string ToJson(CameraPathData data, bool prettyPrint = true)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            return JsonUtility.ToJson(data, prettyPrint);
        }

        public static CameraPathData FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ArgumentException("JSON input cannot be null or empty.", nameof(json));
            }

            return JsonUtility.FromJson<CameraPathData>(json);
        }

        public static string WriteToFile(CameraPathData data, string filePath, bool prettyPrint = true)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Output file path cannot be null or empty.", nameof(filePath));
            }

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = ToJson(data, prettyPrint);
            File.WriteAllText(filePath, json, Encoding.UTF8);
            return json;
        }
    }
}
