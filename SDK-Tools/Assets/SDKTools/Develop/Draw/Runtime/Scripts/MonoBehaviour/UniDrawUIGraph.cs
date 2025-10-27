using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SDKTools.Draw
{
    public class UniDrawUIGraph : MaskableGraphic, IUniDrawGraph
    {
        #region Inspector

        [Header(nameof(UniDrawUIGraph))]
        [SerializeField, Range(1, 120)]
        private int m_MaxCount = 30;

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
        private float m_MaxValue = 1.0f;

        public float MaxValue { get => m_MaxValue; set => m_MaxValue = value; }

        [SerializeField]
        private float m_MinValue = 0.0f;

        public float MinValue { get => m_MinValue; set => m_MinValue = value; }

        [SerializeField]
        private float m_Radius = 0.5f;

        public float PointRadius { get => m_Radius; set => m_Radius = value; }

        [SerializeField, Range(3, 20)]
        private int m_Shape = 6;

        public int PointShape { get => m_Shape; set => m_Shape = value; }

        [SerializeField]
        private Color m_PointColor = Color.green;

        public Color PointColor { get => m_PointColor; set => m_PointColor = value; }

        [SerializeField]
        private float m_Width = 0.3f;

        public float LineWidth { get => m_Width; set => m_Width = value; }

        [SerializeField]
        private Color m_LineColor = Color.gray;

        public Color LineColor { get => m_LineColor; set => m_LineColor = value; }

        #endregion Inspector

        private GlaphValueContainer m_ValueContainer = new GlaphValueContainer();

        public IReadOnlyList<float> Values => m_ValueContainer.Values;

        public void AddValue(float value)
        {
            m_ValueContainer.Add(value);

            if (!ValuePerFrame)
            {
                SetVerticesDirty();
            }
        }

        public void AddValue(IReadOnlyList<float> values)
        {
            m_ValueContainer.Add(values);

            if (!ValuePerFrame)
            {
                SetVerticesDirty();
            }
        }

        public void ClearValues()
        {
            m_ValueContainer.Clear();

            if (!ValuePerFrame)
            {
                SetVerticesDirty();
            }
        }

#if UNITY_EDITOR

        protected override void Reset()
        {
            base.Reset();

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

            if (ValuePerFrame)
            {
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            if (MaxCount == 0) { return; }

            Vector2 prev = Vector2.zero;

            for (int i = 0; i < Values.Count; i++)
            {
                var range = m_MaxValue - m_MinValue;

                if (range == 0) { return; }

                var x = (float)i / (float)MaxCount * rectTransform.rect.width;
                var y = (Values[i] / range - m_MinValue / range) * rectTransform.rect.height;

                var point = new Vector2(x, y);
                var offset = new Vector2((rectTransform.rect.width / 2), (rectTransform.rect.height / 2));

                var draw = point - offset;

                if (i > 0)
                {
                    DrawLine(vh, prev, draw, m_Width, m_LineColor);
                    DrawPoint(vh, prev, m_PointColor);
                }

                if (i == Values.Count - 1)
                {
                    DrawPoint(vh, draw, m_PointColor);
                }

                prev = draw;
            }
        }

        private void AddVert(VertexHelper vh, Vector2 position, Color color)
        {
            var vert = UIVertex.simpleVert;

            vert.position = position;
            vert.color = color;

            vh.AddVert(vert);
        }

        private void DrawPoint(VertexHelper vh, Vector2 position, Color color)
        {
            var index = vh.currentVertCount;

            AddVert(vh, position, color);

            for (int i = 0; i < m_Shape; i++)
            {
                var angle = 2 * Mathf.PI / m_Shape * i;

                var around = position + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * m_Radius;
                AddVert(vh, around, color);

                if (i > 0)
                {
                    vh.AddTriangle(index, index + i, index + i + 1);
                }

                if (i == m_Shape - 1)
                {
                    vh.AddTriangle(index, index + i + 1, index + 1);
                }
            }
        }

        private void DrawPoint(VertexHelper vh, Vector2 position)
        {
            DrawPoint(vh, position, color);
        }

        private void DrawLine(VertexHelper vh, Vector2 start, Vector2 end, float width, Color color)
        {
            var vector = end - start;
            var normal = CalcurateNormal(vector);

            var VertexA = start - normal * width / 2;
            var VertexB = start + normal * width / 2;
            var VertexC = end - normal * width / 2;
            var VertexD = end + normal * width / 2;

            var index = vh.currentVertCount;

            AddVert(vh, VertexA, color);
            AddVert(vh, VertexB, color);
            AddVert(vh, VertexC, color);
            AddVert(vh, VertexD, color);

            vh.AddTriangle(index, index + 1, index + 2);
            vh.AddTriangle(index + 1, index + 2, index + 3);
        }

        private void DrawLine(VertexHelper vh, Vector2 start, Vector2 end, float width)
        {
            DrawLine(vh, start, end, width, color);
        }

        private Vector2 CalcurateNormal(Vector2 vec)
        {
            if (vec.y == 0) { return Vector2.up; }

            var normal = new Vector2(1.0f, -vec.x / vec.y);
            return normal.normalized;
        }
    }
}