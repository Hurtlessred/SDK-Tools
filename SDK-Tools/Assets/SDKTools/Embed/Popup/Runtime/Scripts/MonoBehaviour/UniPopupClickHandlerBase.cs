using System;
using System.Collections;
using System.Collections.Generic;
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

        public event Action<TPopup> OnPopupOpening;

        private readonly DisposableHandler m_Handler = new DisposableHandler();
        private EventTrigger m_EventTrigger;

        protected void Initialize()
        {
            m_Handler.Reset();

            // Setup EventTrigger
            m_EventTrigger = PanelInput.GetComponent<EventTrigger>();
            if (m_EventTrigger == null)
            {
                m_EventTrigger = PanelInput.gameObject.AddComponent<EventTrigger>();
            }

            // Add PointerClick event
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            entry.callback.AddListener((data) => HandlePointerClick((PointerEventData)data));
            m_EventTrigger.triggers.Add(entry);
        }

        protected void Terminate()
        {
            if (m_EventTrigger != null)
            {
                UnityEngine.Object.Destroy(m_EventTrigger);
                m_EventTrigger = null;
            }

            m_Handler.DisposeAll();
        }

        private void HandlePointerClick(PointerEventData eventData)
        {
            if (eventData.button == ButtonType)
            {
                if (FollowCursor)
                {
                    UniPopupItem.Open(this, eventData.position);
                }
                else
                {
                    UniPopupItem.Open(this);
                }
            }
            else
            {
                UniPopupItem.Close();
            }
        }

        private void Update()
        {
#if !UNITY_INPUT_SYSTEM
            // Hack
            if (CloseWhenClickOnOutside && Input.GetMouseButtonDown((int)ButtonType))
            {
                CheckClickOnOutside();
            }
#endif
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