using System;
using UnityEngine;
using SDKTools.Message;

namespace SDKTools.Develop
{
    public class UniConsoleUIGraph : UniConsoleItemBase, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleUIGraph))]
        [SerializeField]
        private UniConsoleScrollItemCommon m_Common = default;

        [SerializeField]
        private UniMessageAdapterUIGraph m_UIGraph = default;

        #endregion Inspector

#if UNITY_EDITOR

        protected virtual void OnValidate()
        {
            if (m_Common == null)
            {
                m_Common = GetComponentInChildren<UniConsoleScrollItemCommon>();
            }

            if (m_UIGraph == null)
            {
                m_UIGraph = GetComponentInChildren<UniMessageAdapterUIGraph>();
            }
        }

#endif

        public IEventWriter<TData> InitializeAsOutput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIGraph.RegisterAsReceiver(name, value);
        }

        public IEventWriter<TData> InitializeAsOutput<TData>(string name, TData value, UniConsoleCustoms.IUIGraph custom)
        {
            var rect = transform as RectTransform;
            var header = m_Common.transform as RectTransform;

            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, custom.ItemHeight);

            m_UIGraph.Graph.PointColor = custom.PointColor;
            m_UIGraph.Graph.LineColor = custom.LineColor;

            m_UIGraph.BackGround.color = custom.BackColor;

            m_UIGraph.Graph.MaxValue = custom.ValueRange;

            m_UIGraph.Graph.ValuePerFrame = custom.ValuePerFrame;
            m_UIGraph.Graph.KeepPreValue = custom.KeepPreValue;

            return InitializeAsOutput(name, value);
        }
    }
}