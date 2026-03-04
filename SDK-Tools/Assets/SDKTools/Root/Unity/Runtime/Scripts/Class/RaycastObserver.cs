using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public class RaycastObserver : IDisposable
    {
        private GameObject m_GameObject;

        private bool m_Hovered;
        public bool Hovered => m_Hovered;

        public event Action<bool> OnHoveredChanged;

        public event Action OnHoverStart;

        public event Action OnHoverEnd;

        private Vector3 m_PointerPosition;

        public event Action<Vector3> OnPointerMoved;

        public event Action<PointerEventData> OnPointerDown;

        public event Action<PointerEventData> OnPointerUp;

        private readonly Stopwatch m_Stopwatch = new Stopwatch();
        public TimeSpan HoverElapsed => m_Stopwatch.Elapsed;

        private MonoBehaviour m_MonoBehaviour;
        private EventTrigger m_EventTrigger;
        private UpdateMonitor m_UpdateMonitor;
        private DisableMonitor m_DisableMonitor;

        public RaycastObserver(MonoBehaviour mono)
        {
            m_MonoBehaviour = mono;
            m_GameObject = mono.gameObject;

            SetupMonitoring();
        }

        private void SetupMonitoring()
        {
            // Setup Update monitoring
            m_UpdateMonitor = m_MonoBehaviour.GetComponent<UpdateMonitor>();
            if (m_UpdateMonitor == null)
            {
                m_UpdateMonitor = m_MonoBehaviour.gameObject.AddComponent<UpdateMonitor>();
            }
            m_UpdateMonitor.OnUpdate += Observe;

            // Setup Disable monitoring
            m_DisableMonitor = m_MonoBehaviour.GetComponent<DisableMonitor>();
            if (m_DisableMonitor == null)
            {
                m_DisableMonitor = m_MonoBehaviour.gameObject.AddComponent<DisableMonitor>();
            }
            m_DisableMonitor.OnDisabled += NoHit;

            // Setup EventTrigger for pointer events
            m_EventTrigger = m_MonoBehaviour.GetComponent<EventTrigger>();
            if (m_EventTrigger == null)
            {
                m_EventTrigger = m_MonoBehaviour.gameObject.AddComponent<EventTrigger>();
            }

            AddEventTrigger(EventTriggerType.PointerDown, HandlePointerDown);
            AddEventTrigger(EventTriggerType.PointerUp, HandlePointerUp);
        }

        private void AddEventTrigger(EventTriggerType type, Action<PointerEventData> callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener((data) => callback((PointerEventData)data));
            m_EventTrigger.triggers.Add(entry);
        }

        private void HandlePointerDown(PointerEventData data)
        {
            if (Hovered)
            {
                OnPointerDown?.Invoke(data);
            }
        }

        private void HandlePointerUp(PointerEventData data)
        {
            if (Hovered)
            {
                OnPointerUp?.Invoke(data);
            }
        }

        private void Observe()
        {
            if (!UniEventSystemGetter.TryGetInstance(out var system))
            {
                return;
            }

            var results = system.UpdateRaycastData();

            if (results.Count == 0)
            {
                NoHit();
                return;
            }

            var result = results[0];

            if (result.isValid && result.gameObject == m_GameObject)
            {
                Hit();
            }
            else
            {
                NoHit();
            }
        }

        private void Hit()
        {
            if (m_Hovered == false)
            {
                SetHovered(true);
                m_Stopwatch.Start();
            }

            if (m_PointerPosition != Input.mousePosition)
            {
                m_Stopwatch.Restart();
                SetPointerPosition(Input.mousePosition);
            }
        }

        private void NoHit()
        {
            if (m_Hovered == true)
            {
                SetHovered(false);
                m_Stopwatch.Stop();
            }
        }

        private void SetHovered(bool value)
        {
            m_Hovered = value;
            OnHoveredChanged?.Invoke(value);

            if (value)
                OnHoverStart?.Invoke();
            else
                OnHoverEnd?.Invoke();
        }

        private void SetPointerPosition(Vector3 value)
        {
            m_PointerPosition = value;
            OnPointerMoved?.Invoke(value);
        }

        public void Dispose()
        {
            if (m_UpdateMonitor != null)
            {
                m_UpdateMonitor.OnUpdate -= Observe;
            }

            if (m_DisableMonitor != null)
            {
                m_DisableMonitor.OnDisabled -= NoHit;
            }

            if (m_EventTrigger != null)
            {
                UnityEngine.Object.Destroy(m_EventTrigger);
            }
        }

        private class UpdateMonitor : MonoBehaviour
        {
            public event Action OnUpdate;

            private void Update()
            {
                OnUpdate?.Invoke();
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