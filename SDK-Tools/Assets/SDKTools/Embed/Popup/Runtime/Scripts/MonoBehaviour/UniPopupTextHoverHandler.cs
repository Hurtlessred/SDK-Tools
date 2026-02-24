using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SDKTools.Popup
{
    public class UniPopupTextHoverHandler : UniPopupHoverHandlerBase<IUniPopupTextItem>
    {
        #region Inspector

        [Header(nameof(UniPopupHoverHandler))]
        [SerializeField]
        private UniPopupTextItemBase m_Popup = default;

        public override IUniPopupTextItem UniPopupItem => m_Popup;

        [SerializeField]
        private Graphic m_PanelInput = default;

        public override Graphic PanelInput => m_PanelInput;

        [SerializeField]
        private float m_IntervalMs = 1000f;

        public override TimeSpan Interval => TimeSpan.FromMilliseconds(m_IntervalMs);

        [SerializeField]
        private bool m_FollowCursor = false;

        public override bool FollowCursor => m_FollowCursor;

        [SerializeField]
        private bool m_EnableTextUpdate = false;

        [SerializeField]
        private string m_Text = default;

        #endregion Inspector

        private void OnEnable()
        {
            Initialize();

            base.OnPopupOpening += HandlePopupOpening;
        }

        private void HandlePopupOpening(IUniPopupTextItem item)
        {
            if (m_EnableTextUpdate)
            {
                item.Text = m_Text;
            }
        }

        private void OnDisable()
        {
            base.OnPopupOpening -= HandlePopupOpening;

            Terminate();
        }
    }
}
