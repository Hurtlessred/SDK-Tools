using System;
using UnityEngine;
using UnityEngine.UI;
using Yggdrasill.Message;

namespace Yggdrasill.Develop
{
    public class UniConsoleUISlider : UniConsoleItemBase, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleUISlider))]
        [SerializeField]
        private UniConsoleScrollItemCommon m_Common = default;

        [SerializeField]
        private UniMessageUISlider m_UISlider = default;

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
                m_UISlider = GetComponentInChildren<UniMessageUISlider>();
            }
        }

#endif

        public IObservable<TData> InitializeAsInput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UISlider.RegisterAsSender(name, value);
        }

        public IObservable<TData> InitializeAsInput<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            m_UISlider.Slider.minValue = custom.MinValue;
            m_UISlider.Slider.maxValue = custom.MaxValue;

            return InitializeAsInput(name, value);
        }

        public IObserver<TData> InitializeAsOutput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UISlider.RegisterAsReceiver(name, value);
        }

        public IObserver<TData> InitializeAsOutput<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            m_UISlider.Slider.minValue = custom.MinValue;
            m_UISlider.Slider.maxValue = custom.MaxValue;

            return InitializeAsOutput(name, value);
        }

        public (IObservable<TData> , IObserver<TData>) InitializeAsIO<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UISlider.RegisterAsIO(name, value);
        }

        public (IObservable<TData>, IObserver<TData>) InitializeAsIO<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            m_UISlider.Slider.minValue = custom.MinValue;
            m_UISlider.Slider.maxValue = custom.MaxValue;

            return InitializeAsIO(name, value);
        }
    }
}