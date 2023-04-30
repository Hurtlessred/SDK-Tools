using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yggdrasill.Popup
{
    public class UniPopupButtonHandler : UniPopupButtonHandlerBase<IUniPopupItem>
    {
        #region Inspector

        [Header(nameof(UniPopupButtonHandler))]
        [SerializeField]
        private UniPopupItemBase m_Popup = default;

        public override IUniPopupItem UniPopupItem => m_Popup;

        [SerializeField]
        private Button m_Button = default;

        public override Button Button => m_Button;

        [SerializeField]
        private bool m_SwitchWhenClick = false;

        [SerializeField]
        private bool m_CloseWhenClickOnOutside = true;

        public override bool CloseWhenClickOnOutside => m_CloseWhenClickOnOutside;

        #endregion Inspector

        private void OnEnable()
        {
            Initialize(m_SwitchWhenClick);        
        }

        private void OnDisable()
        {
            Terminate();
        }
    }
}
