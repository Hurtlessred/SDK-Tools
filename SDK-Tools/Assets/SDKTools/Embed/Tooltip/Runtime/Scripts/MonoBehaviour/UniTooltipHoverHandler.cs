using SDKTools.Popup;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace SDKTools.Tooltip
{
    public class UniTooltipHoverHandler : UniPopupHoverHandlerBase<IUniPopupTextItem>, UniTooltipItem.IObserver
    {
        #region

        void StaticHolder<IUniPopupTextItem>.IObserver.InstanceRegistered(IUniPopupTextItem tooltip)
        {
            var disposer = m_Handler.Reset(tooltip);

            m_Tooltip = tooltip;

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

        void StaticHolder<IUniPopupTextItem>.IObserver.InstanceUnregistered(IUniPopupTextItem tooltip)
        {
            base.OnPopupOpening -= HandlePopupOpening;

            m_Handler.Dispose(tooltip);

            Terminate();

            m_Tooltip = null;
        }

        #endregion

        #region Inspector

        [Header(nameof(UniTooltipHoverHandler))]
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

        private IUniPopupTextItem m_Tooltip = default;

        public override IUniPopupTextItem UniPopupItem => m_Tooltip;

        private CompositeDisposableHandler m_Handler = new CompositeDisposableHandler();

        private void OnEnable()
        {
            UniTooltipItem.Observe(this);
        }

        private void OnDisable()
        {
            UniTooltipItem.Unobserve(this);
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