using System.Collections.Generic;
using UnityEngine;

namespace UnityCameraPathKit
{
    public static class CameraPathSampler
    {
        public static List<CameraKeyframe> SortKeyframes(IEnumerable<CameraKeyframe> source)
        {
            var sorted = new List<CameraKeyframe>();
            if (source == null)
            {
                return sorted;
            }

            foreach (var kf in source)
            {
                if (kf != null)
                {
                    sorted.Add(new CameraKeyframe
                    {
                        time = kf.time,
                        position = kf.position,
                        rotation = kf.rotation,
                        fieldOfView = kf.fieldOfView
                    });
                }
            }

            sorted.Sort((a, b) => a.time.CompareTo(b.time));
            return sorted;
        }

        public static List<CameraKeyframe> Sample(
            IReadOnlyList<CameraKeyframe> sortedKeyframes,
            float sampleRateHz,
            bool useCatmullRom)
        {
            var output = new List<CameraKeyframe>();
            if (sortedKeyframes == null || sortedKeyframes.Count == 0)
            {
                return output;
            }

            if (sortedKeyframes.Count == 1 || sampleRateHz <= 0f)
            {
                for (int i = 0; i < sortedKeyframes.Count; i++)
                {
                    output.Add(sortedKeyframes[i]);
                }
                return output;
            }

            float startTime = sortedKeyframes[0].time;
            float endTime = sortedKeyframes[sortedKeyframes.Count - 1].time;
            float duration = Mathf.Max(0f, endTime - startTime);
            int stepCount = Mathf.Max(1, Mathf.CeilToInt(duration * sampleRateHz));

            for (int step = 0; step <= stepCount; step++)
            {
                float t = step == stepCount
                    ? endTime
                    : startTime + (duration * step / stepCount);

                output.Add(EvaluateAtTime(sortedKeyframes, t, useCatmullRom));
            }

            return output;
        }

        public static CameraKeyframe EvaluateAtTime(
            IReadOnlyList<CameraKeyframe> sortedKeyframes,
            float time,
            bool useCatmullRom)
        {
            int count = sortedKeyframes.Count;
            if (time <= sortedKeyframes[0].time)
            {
                return sortedKeyframes[0];
            }

            if (time >= sortedKeyframes[count - 1].time)
            {
                return sortedKeyframes[count - 1];
            }

            int segIndex = 0;
            for (int i = 0; i < count - 1; i++)
            {
                if (time >= sortedKeyframes[i].time && time <= sortedKeyframes[i + 1].time)
                {
                    segIndex = i;
                    break;
                }
            }

            CameraKeyframe k1 = sortedKeyframes[segIndex];
            CameraKeyframe k2 = sortedKeyframes[segIndex + 1];
            float span = k2.time - k1.time;
            float u = span > Mathf.Epsilon ? Mathf.Clamp01((time - k1.time) / span) : 0f;

            Vector3 pos;
            if (useCatmullRom && count >= 3)
            {
                Vector3 p0 = sortedKeyframes[Mathf.Max(0, segIndex - 1)].position.ToUnity();
                Vector3 p1 = k1.position.ToUnity();
                Vector3 p2 = k2.position.ToUnity();
                Vector3 p3 = sortedKeyframes[Mathf.Min(count - 1, segIndex + 2)].position.ToUnity();
                pos = CatmullRom(p0, p1, p2, p3, u);
            }
            else
            {
                pos = Vector3.Lerp(k1.position.ToUnity(), k2.position.ToUnity(), u);
            }

            Quaternion rot = Quaternion.Slerp(k1.rotation.ToUnity(), k2.rotation.ToUnity(), u);
            float fov = Mathf.Lerp(k1.fieldOfView, k2.fieldOfView, u);

            return new CameraKeyframe
            {
                time = time,
                position = SerializableVector3.FromUnity(pos),
                rotation = SerializableQuaternion.FromUnity(rot),
                fieldOfView = fov
            };
        }

        private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3
            );
        }
    }
}
