using System.Collections.Generic;
using UniRx;
using UnityEngine;

namespace Yggdrasill.Draw
{
    public abstract class UniDrawGraphBase : MonoBehaviour
    {
        #region Inspector

        [Header(nameof(UniDrawGraphBase))]
        [SerializeField]
        private FloatReactiveProperty m_Hight = new FloatReactiveProperty(1.0f);

        public float Hight => m_Hight.Value;

        [SerializeField]
        private FloatReactiveProperty m_Width = new FloatReactiveProperty(1.0f);

        public float Width => m_Width.Value;

        [SerializeField]
        private bool m_DrawFrame = true;

        [SerializeField]
        private Color m_FrameColor = Color.white;

        #endregion Inspector

        protected float HightHarf { get { return Hight / 2; } }

        private Vector3[] m_Frame;

        private List<Vector3> m_LocalFramePoint = new List<Vector3>();

        protected virtual void Awake()
        {
            Observable.Merge(m_Hight, m_Width).Subscribe(_ => GenerateFrameArray());
        }

        private void GenerateFrameArray()
        {
            m_Frame = new Vector3[]
            {
                new Vector3(Width, HightHarf),
                new Vector3(0, HightHarf),
                new Vector3(0, -HightHarf),
                new Vector3(Width, -HightHarf),
            };
        }

        protected virtual void Update()
        {
            if (m_DrawFrame) { DrawFrame(); }

            DrawGraph();
        }

        private void DrawFrame()
        {
            m_LocalFramePoint.Clear();

            for (int i = 0; i < m_Frame.Length; i++)
            {
                m_LocalFramePoint.Add(TransformFramePoint(m_Frame[i]));
            }

            UniDraw.DrawOneStroke(m_LocalFramePoint, m_FrameColor, true);
        }

        private Vector3 TransformFramePoint(Vector3 point)
        {
            return transform.TransformPoint(point);
        }

        protected abstract void DrawGraph();
    }
}