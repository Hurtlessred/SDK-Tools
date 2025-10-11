using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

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

        #endregion

        public bool CanvasEnabled => m_Canvas.enabled;

        private Subject<bool> m_CanvasEnabledChanged = new Subject<bool>();
        public IObservable<bool> OnCanvasEnabledChanged => m_CanvasEnabledChanged;

        protected override void Start()
        {
            base.Start();

			m_CanvasEnabledChanged.AddTo(this);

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

            m_CanvasEnabledChanged.OnNext(CanvasEnabled);
        }

        public void SwitchEnable()
        {
            SetEnable(!CanvasEnabled);
        }
    }
}