using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools.Popup
{
    public abstract class UniPopupButtonHandlerBase<TPopup> : MonoBehaviour, IUniPopupHandler
        where TPopup : IUniPopupItem
    {
        #region abstract

        public abstract TPopup UniPopupItem { get; }

        public abstract Button Button { get; }

        public abstract bool CloseWhenClickOnOutside { get; }

        #endregion

        private readonly Subject<TPopup> m_PopupOpening = new Subject<TPopup>();
        public IObservable<TPopup> OnPopupOpening => m_PopupOpening;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        protected void Initialize(bool modeSwitch = false)
        {
            m_Handler.Reset();

            if (modeSwitch)
            {
                Button
                    .OnClickAsObservable()
                    .Subscribe(x => UniPopupItem.Switch(this))
                    .AddTo(m_Handler.Disposer);
            }
            else
            {
                Button
                    .OnClickAsObservable()
                    .Subscribe(x => UniPopupItem.Open(this))
                    .AddTo(m_Handler.Disposer);
            }

            // Hack
            this.UpdateAsObservable()
                .Where(_ => CloseWhenClickOnOutside)
                .Where(_ => Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                .Where(_ => CheckClickOnOutside())
                .Subscribe(_ => UniPopupItem.Close())
                .AddTo(m_Handler.Disposer);
        }

        protected void Terminate()
        {
            m_Handler.DisposeAll();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (UniPopupItem == null) { return; }

            if (focus)
            {
                // do nothing
            }
            else
            {
                if (CloseWhenClickOnOutside) { UniPopupItem.Close(this); }
            }
        }

        private bool CheckClickOnOutside()
        {
			if (!UniEventSystem.TryGetInstance(out var system))
			{
				return false;
			}

			var results = system.UpdateRaycastData();

            if (results.Count == 0) { return true; }

            var target = results[0];

            if (!target.isValid) { return true; }
            if (target.gameObject == Button.gameObject || target.gameObject == UniPopupItem.gameObject) { return false; }

            if (UniPopupItem.CheckInside(target)) { return false; }

            return true;
        }

        public virtual void OnHandleLost(IUniPopupItem item)
        {            
        }
    }
}