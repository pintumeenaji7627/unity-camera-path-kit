using System.Collections.Generic;
using UnityEngine;

namespace UnityCameraPathKit
{
    public class CameraPathAuthoring : MonoBehaviour
    {
        public string pathName = "CameraPath";
        public bool useCatmullRom = true;
        public List<CameraKeyframe> keyframes = new List<CameraKeyframe>();

        public CameraPathData BuildExportData(float sampleRateHz = 0f, bool? useSplineOverride = null)
        {
            bool useSpline = useSplineOverride ?? useCatmullRom;
            List<CameraKeyframe> sorted = CameraPathSampler.SortKeyframes(keyframes);
            List<CameraKeyframe> exported = sampleRateHz > 0f
                ? CameraPathSampler.Sample(sorted, sampleRateHz, useSpline)
                : sorted;

            float duration = sorted.Count >= 2
                ? Mathf.Max(0f, sorted[sorted.Count - 1].time - sorted[0].time)
                : 0f;

            return new CameraPathData
            {
                pathName = string.IsNullOrWhiteSpace(pathName) ? gameObject.name : pathName,
                interpolation = useSpline ? "CatmullRom" : "Linear",
                sampleRateHz = sampleRateHz,
                duration = duration,
                keyframes = exported
            };
        }

        private void OnDrawGizmos()
        {
            if (keyframes == null || keyframes.Count == 0)
            {
                return;
            }

            List<CameraKeyframe> sorted = CameraPathSampler.SortKeyframes(keyframes);
            Gizmos.color = new Color(0.25f, 0.72f, 1f, 0.9f);

            for (int i = 0; i < sorted.Count; i++)
            {
                Vector3 pos = sorted[i].position.ToUnity();
                Gizmos.DrawSphere(pos, 0.12f);

                if (i < sorted.Count - 1)
                {
                    Gizmos.DrawLine(pos, sorted[i + 1].position.ToUnity());
                }
            }
        }
    }
}
