using System;
using System.Collections;
using System.Collections.Generic;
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

        public event Action<TPopup> OnPopupOpening;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        protected void Initialize(bool modeSwitch = false)
        {
            m_Handler.Reset();

            if (modeSwitch)
            {
                Button.onClick.AddListener(() => UniPopupItem.Switch(this));
            }
            else
            {
                Button.onClick.AddListener(() => UniPopupItem.Open(this));
            }
        }

        private void Update()
        {
            // Hack
            if (CloseWhenClickOnOutside && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
            {
                if (CheckClickOnOutside())
                {
                    UniPopupItem.Close();
                }
            }
        }

        protected void Terminate()
        {
            if (Button != null)
            {
                Button.onClick.RemoveAllListeners();
            }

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