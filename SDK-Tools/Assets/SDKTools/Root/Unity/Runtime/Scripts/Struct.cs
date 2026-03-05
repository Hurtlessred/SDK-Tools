using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SDKTools
{
    /// <summary>
    /// 有向線分のデータ構造体
    /// </summary>
    [Serializable]
    public struct OrientedSegment
    {
        #region Static

        /// <summary>
        /// ゼロの OrientedSegment を返す
        /// </summary>
        public static OrientedSegment zero
        {
            get { return new OrientedSegment(Vector3.zero, Vector3.zero); }
        }

        /// <summary>
        /// 線分をローカル空間からワールド空間に変換する
        /// </summary>
        /// <param name="segment"></param>
        /// <param name="transform"></param>
        /// <returns></returns>
        public static OrientedSegment Transform(OrientedSegment segment, Transform transform)
        {
            return new OrientedSegment(transform.TransformPoint(segment.InitialPoint), transform.TransformPoint(segment.TerminalPoint));
        }

        /// <summary>
        /// 線分をワールド空間からローカル空間に変換する
        /// </summary>
        /// <param name="segment"></param>
        /// <param name="transform"></param>
        /// <returns></returns>
        public static OrientedSegment InverseTransform(OrientedSegment segment, Transform transform)
        {
            return new OrientedSegment(transform.InverseTransformPoint(segment.InitialPoint), transform.InverseTransformPoint(segment.TerminalPoint));
        }

        /// <summary>
        /// 与えられた線分群の平均線分を計算する
        /// </summary>
        /// <param name="segments"></param>
        /// <returns></returns>
        public static OrientedSegment Average(IEnumerable<OrientedSegment> segments)
        {
            int count = segments.Count();

            if (count == 0) { return zero; }

            Vector3 initialPoint = Vector3.zero;
            Vector3 terminalPoint = Vector3.zero;

            foreach (var segment in segments)
            {
                initialPoint += segment.InitialPoint;
                terminalPoint += segment.TerminalPoint;
            }

            initialPoint /= count;
            terminalPoint /= count;

            return new OrientedSegment(initialPoint, terminalPoint);
        }

        /// <summary>
        /// パラメータの重みを考慮して線分群の加重平均初期点を計算する
        /// </summary>
        /// <param name="segments"></param>
        /// <returns></returns>
        public static Vector3 WeightedAverageOfInitial(IEnumerable<OrientedSegment> segments)
        {
            var segmentsHasLength = segments.Where(s => s.HasLength);

            if (segmentsHasLength.Count() == 0)
            {
                throw new ArgumentException("Count of OrientedSegment.HasLength is zero");
            }

            Vector3 initialPoint = Vector3.zero;
            float totalLength = segmentsHasLength.Select(s => s.Length).Sum();

            foreach (var segment in segmentsHasLength)
            {
                initialPoint += segment.InitialPoint * (segment.Length / totalLength);
            }

            return initialPoint;
        }

        #endregion Static

        private const float Error = 0.001f;

        #region Inspector

        [SerializeField]
        private Vector3 m_InitialPoint;

        /// <summary>
        /// 線分の始点位置
        /// </summary>
        public Vector3 InitialPoint { get => m_InitialPoint; }

        [SerializeField]
        private Vector3 m_TerminalPoint;

        /// <summary>
        /// 線分の終点位置
        /// </summary>
        public Vector3 TerminalPoint { get => m_TerminalPoint; }

        #endregion Inspector

        /// <summary>
        /// 始点から終点へのベクトル
        /// </summary>
        public Vector3 Vector
        {
            get { return TerminalPoint - InitialPoint; }
        }

        /// <summary>
        /// 始点から終点への正規化ベクトル
        /// </summary>
        public Vector3 VectorNormalized
        {
            get { return Vector.normalized; }
        }

        /// <summary>
        /// 線分の長さ
        /// </summary>
        public float Length { get => Vector.magnitude; }

        /// <summary>
        /// 線分が長さを持つかどうか
        /// </summary>
        public bool HasLength
        {
            get { return Mathf.Abs(Length) > Error; }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="initialPoint"></param>
        /// <param name="terminalPoint"></param>
        public OrientedSegment(Vector3 initialPoint, Vector3 terminalPoint)
        {
            m_InitialPoint = initialPoint;
            m_TerminalPoint = terminalPoint;
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="segment"></param>
        public OrientedSegment(OrientedSegment segment)
        {
            m_InitialPoint = segment.InitialPoint;
            m_TerminalPoint = segment.TerminalPoint;
        }

        /// <summary>
        /// 線分の長さに値を乗算する
        /// </summary>
        /// <param name="f"></param>
        public OrientedSegment Multiply(float f)
        {
            var terminal = InitialPoint + Vector * f;

            return new OrientedSegment(InitialPoint, terminal);
        }

        public OrientedSegment ToRatio(float length)
        {
            var terminal = InitialPoint + Vector.normalized * (Vector.magnitude / length);

            return new OrientedSegment(InitialPoint, terminal);
        }

        public OrientedSegment MoveTowardsAsVector(OrientedSegment target, float limit)
        {
            var vector = Vector3.MoveTowards(Vector, target.Vector, limit);

            return new OrientedSegment(target.InitialPoint, target.InitialPoint + vector);
        }

        public OrientedSegment MoveTowardsAsSegment(OrientedSegment target, float limit)
        {
            var initial = Vector3.MoveTowards(InitialPoint, target.InitialPoint, limit);
            var terminal = Vector3.MoveTowards(TerminalPoint, target.TerminalPoint, limit);

            return new OrientedSegment(initial, terminal);
        }

        public OrientedSegment RotateTowardsAsVector(OrientedSegment target, float limitRadian, float limitDistance)
        {
            var vector = Vector3.RotateTowards(Vector, target.Vector, limitRadian, limitDistance);

            return new OrientedSegment(target.InitialPoint, target.InitialPoint + vector);
        }

        /// <summary>
        /// レイを計算する
        /// </summary>
        /// <returns></returns>
        public Ray ToRay()
        {
            return new Ray(InitialPoint, VectorNormalized);
        }

        /// <summary>
        /// 平面に投影された線分を計算する
        /// </summary>
        /// <param name="planeNormal"></param>
        /// <returns></returns>
        public OrientedSegment ProjectOnPlane(Vector3 planeNormal)
        {
            var terminal = InitialPoint + Vector3.ProjectOnPlane(Vector, planeNormal);

            return new OrientedSegment(InitialPoint, terminal);
        }

        /// <summary>
        /// 線分上の最近接点を計算する
        /// </summary>
        /// <param name="point"></param>
        /// <param name="applyLimit"></param>
        /// <returns></returns>
        public Vector3 ClosestPointOnSegment(Vector3 point, bool applyLimit = false)
        {
            var disatance = Vector3.Dot(Vector.normalized, point - InitialPoint);

            if (applyLimit) { disatance = Mathf.Clamp(disatance, 0, Length); }

            return InitialPoint + Vector.normalized * disatance;
        }

        /// <summary>
        /// 線分上の点を計算する
        /// </summary>
        /// <param name="ratio"></param>
        /// <returns></returns>
        public Vector3 PointOnSegment(float ratio)
        {
            var disatance = Length * ratio;

            return InitialPoint + Vector.normalized * disatance;
        }
    }
}