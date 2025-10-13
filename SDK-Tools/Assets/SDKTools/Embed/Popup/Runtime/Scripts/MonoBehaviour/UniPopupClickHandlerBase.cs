using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;

#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SDKTools.Popup
{
    public abstract class UniPopupClickHandlerBase<TPopup> : MonoBehaviour, IUniPopupHandler
        where TPopup : IUniPopupItem
    {
        #region abstract

        public abstract TPopup UniPopupItem { get; }

        public abstract UIBehaviour PanelInput { get; }

        public abstract PointerEventData.InputButton ButtonType { get; }

        public abstract bool FollowCursor { get; }

        public abstract bool CloseWhenClickOnOutside { get; }

        #endregion

        private readonly Subject<TPopup> m_PopupOpening = new Subject<TPopup>();
        public IObservable<TPopup> OnPopupOpening => m_PopupOpening;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        protected void Initialize()
        {
            m_Handler.Reset();

            PanelInput
                .OnPointerClickAsObservable()
                .Where(_ => FollowCursor)
                .Where(x => x.button == ButtonType)
                .Subscribe(x => UniPopupItem.Open(this, x.position))
                .AddTo(m_Handler.Disposer);

            PanelInput
                .OnPointerClickAsObservable()
                .Where(_ => !FollowCursor)
                .Where(x => x.button == ButtonType)
                .Subscribe(x => UniPopupItem.Open(this))
                .AddTo(m_Handler.Disposer);

            PanelInput
                .OnPointerClickAsObservable()
                .Where(x => x.button != ButtonType)
                .Subscribe(_ => UniPopupItem.Close())
                .AddTo(m_Handler.Disposer);

#if UNITY_INPUT_SYSTEM


#else
            // Hack
            this.UpdateAsObservable()
                .Where(_ => CloseWhenClickOnOutside)
                .Where(_ => Input.GetMouseButtonDown((int)ButtonType))
                .Subscribe(_ => CheckClickOnOutside())
                .AddTo(m_Handler.Disposer);
#endif
        }

        protected void Terminate()
        {
            m_Handler.DisposeAll();
        }

        private void CheckClickOnOutside()
        {
			if (!UniEventSystem.TryGetInstance(out var system))
			{
				return;
			}

			var results = system.UpdateRaycastData();

            if (results.Count == 0) { return; }

            var target = results[0];

            if (target.isValid && (target.gameObject == PanelInput.gameObject || target.gameObject == UniPopupItem.gameObject)) { return; }

            UniPopupItem.Close();
        }

        public virtual void OnHandleLost(IUniPopupItem item)
        {            
        }
    }
}