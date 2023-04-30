using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Yggdrasill.Popup
{
	public class UniPopupClickHandler : UniPopupClickHandlerBase<IUniPopupItem>
    {
        #region Inspector

        [Header(nameof(UniPopupClickHandler))]
        [SerializeField]
        private UniPopupItemBase m_Popup = default;

        public override IUniPopupItem UniPopupItem => m_Popup;

        [SerializeField]
        private UIBehaviour m_PanelInput = default;

        public override UIBehaviour PanelInput => m_PanelInput;

        [SerializeField]
        private PointerEventData.InputButton m_ButtonType = default;

        public override PointerEventData.InputButton ButtonType => m_ButtonType;

        [SerializeField]
        private bool m_FollowCursor = true;

        public override bool FollowCursor => m_FollowCursor;

        [SerializeField]
        private bool m_CloseWhenClickOnOutside = true;

        public override bool CloseWhenClickOnOutside => m_CloseWhenClickOnOutside;

        #endregion Inspector

        private void OnEnable()
        {
            Initialize();        
        }

        private void OnDisable()
        {
            Terminate();
        }
    }
}
