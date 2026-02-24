using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public class UIHoverHandlerEvent : IUIHoverHandler, IDisposable
    {
        private bool m_Hovered;
        public bool Hovered => m_Hovered;

        public event Action OnHoverStart;
        public event Action OnHoverEnd;

        private bool m_HoverInRect;
        public bool HoverInRect => m_HoverInRect;

        public event Action OnHoverInRectEnter;
        public event Action OnHoverInRectExit;

        public bool HandleEnabled { get; set; } = true;

        private MonoBehaviour m_MonoBehaviour;
        private EventTrigger m_EventTrigger;
        private DisableMonitor m_DisableMonitor;

        public UIHoverHandlerEvent(MonoBehaviour mono)
        {
            m_MonoBehaviour = mono;

            // Setup EventTrigger
            m_EventTrigger = mono.GetComponent<EventTrigger>();
            if (m_EventTrigger == null)
            {
                m_EventTrigger = mono.gameObject.AddComponent<EventTrigger>();
            }

            AddEventTrigger(EventTriggerType.PointerEnter, HandlePointerEnter);
            AddEventTrigger(EventTriggerType.PointerExit, HandlePointerExit);

            // Monitor OnDisable
            m_DisableMonitor = mono.GetComponent<DisableMonitor>();
            if (m_DisableMonitor == null)
            {
                m_DisableMonitor = mono.gameObject.AddComponent<DisableMonitor>();
            }
            m_DisableMonitor.OnDisabled += HandleDisabled;
        }

        private void AddEventTrigger(EventTriggerType type, Action<PointerEventData> callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener((data) => callback((PointerEventData)data));
            m_EventTrigger.triggers.Add(entry);
        }

        private void HandlePointerEnter(PointerEventData data)
        {
            if (!HandleEnabled) return;

            SetHovered(true);
            SetHoverInRect(true);
        }

        private void HandlePointerExit(PointerEventData data)
        {
            SetHovered(false);
            SetHoverInRect(false);
        }

        private void HandleDisabled()
        {
            SetHovered(false);
            SetHoverInRect(false);
        }

        private void SetHovered(bool value)
        {
            if (m_Hovered == value) return;
            m_Hovered = value;

            if (value)
                OnHoverStart?.Invoke();
            else
                OnHoverEnd?.Invoke();
        }

        private void SetHoverInRect(bool value)
        {
            if (m_HoverInRect == value) return;
            m_HoverInRect = value;

            if (value)
                OnHoverInRectEnter?.Invoke();
            else
                OnHoverInRectExit?.Invoke();
        }

        public void Dispose()
        {
            if (m_DisableMonitor != null)
            {
                m_DisableMonitor.OnDisabled -= HandleDisabled;
            }

            if (m_EventTrigger != null)
            {
                #if UNITY_EDITOR
                if (Application.isPlaying)
                    UnityEngine.Object.Destroy(m_EventTrigger);
                else
                    UnityEngine.Object.DestroyImmediate(m_EventTrigger);
                #else
                UnityEngine.Object.Destroy(m_EventTrigger);
                #endif
            }
        }

        private class DisableMonitor : MonoBehaviour
        {
            public event Action OnDisabled;

            private void OnDisable()
            {
                OnDisabled?.Invoke();
            }
        }
    }
}