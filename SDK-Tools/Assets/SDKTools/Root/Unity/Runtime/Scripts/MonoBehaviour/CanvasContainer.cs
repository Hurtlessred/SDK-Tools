using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public class CanvasContainer : UIBehaviour
    {
        #region Inspector

        [SerializeField]
        private Canvas m_Canvas = default;

        public Canvas Canvas => m_Canvas;

        [SerializeField]
        private CanvasGroup m_CanvasGroup = default;

        public CanvasGroup CanvasGroup => m_CanvasGroup;

        #endregion Inspector

        public bool CanvasEnabled => m_Canvas.enabled;

        public event Action<bool> OnCanvasEnabledChanged;

        protected override void Start()
        {
            base.Start();

            SetEnable(CanvasEnabled);
        }

        public void SetEnable(bool enable)
        {
            if (m_Canvas != null)
            {
                m_Canvas.enabled = enable;
            }

            if (m_CanvasGroup != null)
            {
                m_CanvasGroup.blocksRaycasts = enable;
            }

            OnCanvasEnabledChanged?.Invoke(CanvasEnabled);
        }

        public void SwitchEnable()
        {
            SetEnable(!CanvasEnabled);
        }
    }
}