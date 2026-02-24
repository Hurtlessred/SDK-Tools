using System;
using UnityEngine;
using UnityEngine.UI;
using SDKTools.Message;

namespace SDKTools.Develop
{
    public class UniConsoleUISlider : UniConsoleItemBase, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleUISlider))]
        [SerializeField]
        private UniConsoleScrollItemCommon m_Common = default;

        [SerializeField]
        private UniMessageAdapterUISlider m_UISlider = default;

        #endregion Inspector

#if UNITY_EDITOR

        protected virtual void OnValidate()
        {
            if (m_Common == null)
            {
                m_Common = GetComponentInChildren<UniConsoleScrollItemCommon>();
            }

            if (m_UISlider == null)
            {
                m_UISlider = GetComponentInChildren<UniMessageAdapterUISlider>();
            }
        }

#endif

        public IEventReader<TData> InitializeAsInput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UISlider.RegisterAsSender(name, value);
        }

        public IEventReader<TData> InitializeAsInput<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            m_UISlider.Slider.minValue = custom.MinValue;
            m_UISlider.Slider.maxValue = custom.MaxValue;

            return InitializeAsInput(name, value);
        }

        public IEventWriter<TData> InitializeAsOutput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UISlider.RegisterAsReceiver(name, value);
        }

        public IEventWriter<TData> InitializeAsOutput<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            m_UISlider.Slider.minValue = custom.MinValue;
            m_UISlider.Slider.maxValue = custom.MaxValue;

            return InitializeAsOutput(name, value);
        }

        public (IEventReader<TData> , IEventWriter<TData>) InitializeAsIO<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UISlider.RegisterAsIO(name, value);
        }

        public (IEventReader<TData>, IEventWriter<TData>) InitializeAsIO<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            m_UISlider.Slider.minValue = custom.MinValue;
            m_UISlider.Slider.maxValue = custom.MaxValue;

            return InitializeAsIO(name, value);
        }
    }
}