using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public class UIClickHandler : IUIClickHandler, IDisposable
    {
        public event Action<PointerEventData> OnClicked;
        public event Action<PointerEventData> OnSingleClicked;
        public event Action<PointerEventData> OnDoubleClicked;

        public event Action<PointerEventData> OnInitializePotentialDrag;
        public event Action<PointerEventData> OnBiginDrag;
        public event Action<PointerEventData> OnDrag;
        public event Action<PointerEventData> OnEndDrag;

        private bool m_Waiting = false;
        private bool m_Dragged = false;
        private PointerEventData m_PendingClickData;

        private MonoBehaviour m_MonoBehaviour;
        private EventTrigger m_EventTrigger;
        private float m_IntervalSeconds;
        private Coroutine m_WaitCoroutine;

        public UIClickHandler(MonoBehaviour mono, float intervalSeconds = 0.25f)
        {
            m_MonoBehaviour = mono;
            m_IntervalSeconds = intervalSeconds;

            // Setup EventTrigger
            m_EventTrigger = mono.GetComponent<EventTrigger>();
            if (m_EventTrigger == null)
            {
                m_EventTrigger = mono.gameObject.AddComponent<EventTrigger>();
            }

            AddEventTrigger(EventTriggerType.PointerClick, HandlePointerClick);
            AddEventTrigger(EventTriggerType.InitializePotentialDrag, data => OnInitializePotentialDrag?.Invoke(data));
            AddEventTrigger(EventTriggerType.BeginDrag, HandleBeginDrag);
            AddEventTrigger(EventTriggerType.Drag, data => OnDrag?.Invoke(data));
            AddEventTrigger(EventTriggerType.EndDrag, data => OnEndDrag?.Invoke(data));
        }

        private void AddEventTrigger(EventTriggerType type, Action<PointerEventData> callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener((data) => callback((PointerEventData)data));
            m_EventTrigger.triggers.Add(entry);
        }

        private void HandlePointerClick(PointerEventData data)
        {
            if (CheckDragged()) return;

            OnClicked?.Invoke(data);

            if (!m_Waiting)
            {
                m_Waiting = true;
                m_PendingClickData = data;
                m_WaitCoroutine = m_MonoBehaviour.StartCoroutine(WaitForSecondClick(data));
            }
            else
            {
                if (m_WaitCoroutine != null)
                {
                    m_MonoBehaviour.StopCoroutine(m_WaitCoroutine);
                    m_WaitCoroutine = null;
                }
                m_Waiting = false;
                OnDoubleClicked?.Invoke(data);
            }
        }

        private void HandleBeginDrag(PointerEventData data)
        {
            m_Dragged = true;
            OnBiginDrag?.Invoke(data);
        }

        private IEnumerator WaitForSecondClick(PointerEventData data)
        {
            yield return new WaitForSeconds(m_IntervalSeconds);

            if (m_Waiting)
            {
                m_Waiting = false;
                OnSingleClicked?.Invoke(data);
            }
        }

        private bool CheckDragged()
        {
            var dragged = m_Dragged;
            m_Dragged = false;
            return dragged;
        }

        public void Dispose()
        {
            if (m_WaitCoroutine != null && m_MonoBehaviour != null)
            {
                m_MonoBehaviour.StopCoroutine(m_WaitCoroutine);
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
    }
}