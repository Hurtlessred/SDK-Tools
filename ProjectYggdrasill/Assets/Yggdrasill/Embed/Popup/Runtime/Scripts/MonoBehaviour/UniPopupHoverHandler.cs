using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Yggdrasill.Popup
{
    public class UniPopupHoverHandler : UniPopupHoverHandlerBase<IUniPopupItem>
    {
        #region Inspector

        [Header(nameof(UniPopupHoverHandler))]
        [SerializeField]
        private UniPopupItemBase m_Popup = default;

        public override IUniPopupItem UniPopupItem => m_Popup;

        [SerializeField]
        private Graphic m_PanelInput = default;

        public override Graphic PanelInput => m_PanelInput;

        [SerializeField, FormerlySerializedAs("m_Iinterval")]
        private float m_IntervalMs = 1000f;

        public override TimeSpan Interval => TimeSpan.FromMilliseconds(m_IntervalMs);

        [SerializeField]
        private bool m_FollowCursor = false;

        public override bool FollowCursor => m_FollowCursor;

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
