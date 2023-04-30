using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Yggdrasill.Popup;

namespace Yggdrasill.Tooltip
{
    public class UniTooltipHoverHandler : UniPopupHoverHandlerBase<IUniPopupTextItem>
    {
        #region Inspector

        [Header(nameof(UniTooltipHoverHandler))]
        [SerializeField]
        private Graphic m_PanelInput = default;

        public override Graphic PanelInput => m_PanelInput;

        [SerializeField, FormerlySerializedAs("m_Interval")]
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

        private IUniPopupTextItem m_Tooltip = default;

        public override IUniPopupTextItem UniPopupItem => m_Tooltip;

        private CompositeDisposableHandler m_Handler = new CompositeDisposableHandler();

        private void Start()
        {
            UniTooltipItem.RegisterAction(OnTooltipEnabled, OnTooltipDisabled).AddTo(this);
        }

        private void OnTooltipEnabled(IUniPopupTextItem tooltip)
        {
            var disposer = m_Handler.Reset(tooltip);

            m_Tooltip = tooltip;

            Initialize();

            base.OnPopupOpening
                .Where(_ => m_EnableTextUpdate)
                .Subscribe(x => x.Text = m_Text)
                .AddTo(disposer);
        }

        private void OnTooltipDisabled(IUniPopupTextItem tooltip)
        {
            m_Handler.Dispose(tooltip);

            Terminate();

            m_Tooltip = null;
        }

        private void OnDestroy()
        {
            m_Handler.DisposeAll();

            if (m_Tooltip != null)
            {
                Terminate();
            }
        }
    }
}