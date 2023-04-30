namespace Yggdrasill.Extensions
{
    public static class NumericsExtention
    {
        public static UnityEngine.Vector3 Convert(this System.Numerics.Vector3 v)
        {
            return new UnityEngine.Vector3(v.X, v.Y, v.Z);
        }

        public static System.Numerics.Vector3 Convert(this UnityEngine.Vector3 v)
        {
            return new System.Numerics.Vector3(v.x, v.y, v.z);
        }

        public static UnityEngine.Quaternion Convert(this System.Numerics.Quaternion v)
        {
            return new UnityEngine.Quaternion(v.X, v.Y, v.Z, v.W);
        }

        public static System.Numerics.Quaternion Convert(this UnityEngine.Quaternion v)
        {
            return new System.Numerics.Quaternion(v.x, v.y, v.z, v.w);
        }
    }
}