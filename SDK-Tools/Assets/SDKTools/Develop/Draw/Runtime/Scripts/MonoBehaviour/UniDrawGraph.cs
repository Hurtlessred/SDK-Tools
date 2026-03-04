using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Draw
{
    public class UniDrawGraph : UniDrawGraphBase, IUniDrawGraph, IBrakable
    {
        void IBrakable.OnBrake()
        {
        }

        #region Inspector

        [Header(nameof(UniDrawGraph))]
        [SerializeField]
        private float m_Range = 1.0f;

        public float ValueRange => m_Range;

        [SerializeField, Range(1, 300)]
        private int m_MaxCount = 90;

        public int MaxCount
        {
            get => m_MaxCount;
            set
            {
                m_MaxCount = value;
                m_ValueContainer.MaxValueCount = value;
            }
        }

        [SerializeField]
        private bool m_ValuePerFrame = true;

        public bool ValuePerFrame
        {
            get => m_ValuePerFrame;
            set
            {
                m_ValuePerFrame = value;
                m_ValueContainer.ValuePerFrame = value;
            }
        }

        [SerializeField]
        private bool m_KeepPreValue = true;

        public bool KeepPreValue
        {
            get => m_KeepPreValue;
            set
            {
                m_KeepPreValue = value;
                m_ValueContainer.KeepPreValue = value;
            }
        }

        [SerializeField]
        private Color m_GraphColor = Color.white;

        public Color GraphColor
        { get { return m_GraphColor; } }

        #endregion Inspector

        private GlaphValueContainer m_ValueContainer = new GlaphValueContainer();

        public IReadOnlyList<float> Values => m_ValueContainer.Values;

        private List<Vector3> m_StrokeData = new List<Vector3>();

        public void AddValue(float value)
        {
            m_ValueContainer.Add(value);
        }

        public void AddValue(IReadOnlyList<float> values)
        {
            m_ValueContainer.Add(values);
        }

        public void ClearValues()
        {
            m_ValueContainer.Clear();
        }

#if UNITY_EDITOR

        protected virtual void Reset()
        {
            m_ValueContainer.MaxValueCount = MaxCount;
        }

#endif

        protected override void Awake()
        {
            base.Awake();

            m_ValueContainer = new GlaphValueContainer(MaxCount);
            m_ValueContainer.ValuePerFrame = ValuePerFrame;
            m_ValueContainer.KeepPreValue = KeepPreValue;
        }

        protected virtual void LateUpdate()
        {
            m_ValueContainer.EndOneFrame();
        }

        protected override void DrawGraph()
        {
            m_StrokeData.Clear();

            for (int i = 0; i < Values.Count; i++)
            {
                m_StrokeData.Add(CalcVectorAt(i, Values[i]));
            }

            UniDraw.DrawOneStroke(m_StrokeData, GraphColor);
        }

        private Vector3 CalcVectorAt(int index, float value)
        {
            Vector3 point = Vector3.zero;

            point.x = ((float)index / MaxCount) * Width;
            point.y = (value / ValueRange) * HightHarf;

            return transform.TransformPoint(point);
        }
    }
}