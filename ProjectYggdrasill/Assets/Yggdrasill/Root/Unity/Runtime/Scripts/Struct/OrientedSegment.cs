using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Yggdrasill
{
    /// <summary>
    /// Data struct for oriented segment
    /// </summary>
    [Serializable]
    public struct OrientedSegment
    {
        #region Static

        /// <summary>
        /// return zero OrientedSegment
        /// </summary>
        public static OrientedSegment zero
        {
            get { return new OrientedSegment(Vector3.zero, Vector3.zero); }
        }

        /// <summary>
        /// Transforms segment from local space to world space.
        /// </summary>
        /// <param name="segment"></param>
        /// <param name="transform"></param>
        /// <returns></returns>
        public static OrientedSegment Transform(OrientedSegment segment, Transform transform)
        {
            return new OrientedSegment(transform.TransformPoint(segment.InitialPoint), transform.TransformPoint(segment.TerminalPoint));
        }

        /// <summary>
        /// Transforms segment from world space to local space.
        /// </summary>
        /// <param name="segment"></param>
        /// <param name="transform"></param>
        /// <returns></returns>
        public static OrientedSegment InverseTransform(OrientedSegment segment, Transform transform)
        {
            return new OrientedSegment(transform.InverseTransformPoint(segment.InitialPoint), transform.InverseTransformPoint(segment.TerminalPoint));
        }

        /// <summary>
        /// Calucrate average segment from given segments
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
        /// Calculate the average segment from given segments considering the weight of a parameter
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
        /// The position of a segment start
        /// </summary>
        public Vector3 InitialPoint { get => m_InitialPoint; }

        [SerializeField]
        private Vector3 m_TerminalPoint;

        /// <summary>
        /// The position of a segment end
        /// </summary>
        public Vector3 TerminalPoint { get => m_TerminalPoint; }

        #endregion Inspector

        /// <summary>
        /// The vector of start to end
        /// </summary>
        public Vector3 Vector
        {
            get { return TerminalPoint - InitialPoint; }
        }

        /// <summary>
        /// The normalized vector of start to end
        /// </summary>
        public Vector3 VectorNormalized
        {
            get { return Vector.normalized; }
        }

        /// <summary>
        /// The length of a segment
        /// </summary>
        public float Length { get => Vector.magnitude; }

        /// <summary>
        /// The segment has a length or not
        /// </summary>
        public bool HasLength
        {
            get { return Mathf.Abs(Length) > Error; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="initialPoint"></param>
        /// <param name="terminalPoint"></param>
        public OrientedSegment(Vector3 initialPoint, Vector3 terminalPoint)
        {
            m_InitialPoint = initialPoint;
            m_TerminalPoint = terminalPoint;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="segment"></param>
        public OrientedSegment(OrientedSegment segment)
        {
            m_InitialPoint = segment.InitialPoint;
            m_TerminalPoint = segment.TerminalPoint;
        }

        /// <summary>
        /// Multiply value to the segment length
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
        /// Calculate the ray
        /// </summary>
        /// <returns></returns>
        public Ray ToRay()
        {
            return new Ray(InitialPoint, VectorNormalized);
        }

        /// <summary>
        /// Calculate the segment projected on the plane
        /// </summary>
        /// <param name="planeNormal"></param>
        /// <returns></returns>
        public OrientedSegment ProjectOnPlane(Vector3 planeNormal)
        {
            var terminal = InitialPoint + Vector3.ProjectOnPlane(Vector, planeNormal);

            return new OrientedSegment(InitialPoint, terminal);
        }

        /// <summary>
        /// Calculate the closest point on segment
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
        /// Calculate the point on the segment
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