using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Yggdrasill
{
    public class CanvasContainer : UIBehaviour
    {
        #region Inspector

        [SerializeField, FormerlySerializedAs("_TargetCanvas")]
        private Canvas m_Canvas = default;

        public Canvas Canvas => m_Canvas;

        [SerializeField, FormerlySerializedAs("_TargetCanvasGroupe")]
        private CanvasGroup m_CanvasGroup = default;

        public CanvasGroup CanvasGroup => m_CanvasGroup;

        #endregion

        public bool CanvasEnabled => m_Canvas.enabled;

        private Subject<bool> m_CanvasEnabledChanged = new Subject<bool>();
        public IObservable<bool> OnCanvasEnabledChanged => m_CanvasEnabledChanged;

        protected override void Start()
        {
            base.Start();

            SetEnable(CanvasEnabled);
        }

        protected override void OnDestroy()
        {
            m_CanvasEnabledChanged.Dispose();
        }

        public void SetEnable(bool enable)
        {
            m_Canvas.enabled = enable;
            m_CanvasGroup.blocksRaycasts = enable;

            m_CanvasEnabledChanged.OnNext(CanvasEnabled);
        }

        public void SwitchEnable()
        {
            SetEnable(!CanvasEnabled);
        }
    }
}