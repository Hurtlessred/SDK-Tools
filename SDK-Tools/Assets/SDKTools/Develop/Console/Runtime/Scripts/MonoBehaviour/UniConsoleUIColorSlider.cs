using SDKTools.Message;
using System;
using System.Collections.Generic;
using UnityEngine;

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

        public IEventReader<TData> InitializeAsInput<TData>(string name, TData value)
        {
            m_Common.Initialize(name, this);

            return m_UIColorSlider.RegisterAsSender(name, value);
        }

        public IEventReader<TData> InitializeAsInput<TData>(string name, TData value, UniConsoleCustoms.IColorSlider custom)
        {
            return InitializeAsInput(name, value);
        }
    }
}
