using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using SDKTools.Message;

namespace SDKTools.Develop
{
	public class UniConsoleUIColorSlider : UniConsoleItemBase, IUniConsoleItem
    {
        #region Inspector

        [Header(nameof(UniConsoleUIColorSlider))]
        [SerializeField]
        private UniConsoleScrollItemCommon m_Common = default;

        [SerializeField]
        private UniMessageAdapterColorSlider m_UIColorSlider = default;

        #endregion Inspector

        public IObservable<TData> InitializeAsInput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIColorSlider.RegisterAsSender(name, value);
        }

        public IObservable<TData> InitializeAsInput<TData>(string name, TData value, UniConsoleCustoms.IColorSlider custom)
        {
            return InitializeAsInput(name, value);
        }
    }
}
