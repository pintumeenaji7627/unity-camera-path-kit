using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityCameraPathKit
{
    [Serializable]
    public struct SerializableVector3
    {
        public float x;
        public float y;
        public float z;

        public SerializableVector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static SerializableVector3 FromUnity(Vector3 v) => new SerializableVector3(v.x, v.y, v.z);
        public Vector3 ToUnity() => new Vector3(x, y, z);
    }

    [Serializable]
    public struct SerializableQuaternion
    {
        public float x;
        public float y;
        public float z;
        public float w;

        public SerializableQuaternion(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static SerializableQuaternion FromUnity(Quaternion q) => new SerializableQuaternion(q.x, q.y, q.z, q.w);
        public Quaternion ToUnity() => new Quaternion(x, y, z, w);
    }

    [Serializable]
    public class CameraKeyframe
    {
        public float time;
        public SerializableVector3 position;
        public SerializableQuaternion rotation = new SerializableQuaternion(0f, 0f, 0f, 1f);
        public float fieldOfView = 60f;
    }

    [Serializable]
    public class CameraPathData
    {
        public string schemaVersion = "1.0.0";
        public string pathName = "CameraPath";
        public string coordinateSystem = "Unity_LeftHanded_YUp";
        public string interpolation = "CatmullRom";
        public float sampleRateHz;
        public float duration;
        public List<CameraKeyframe> keyframes = new List<CameraKeyframe>();
    }
}
