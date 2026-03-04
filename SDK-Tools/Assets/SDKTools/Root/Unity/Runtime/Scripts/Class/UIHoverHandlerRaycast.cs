using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools
{
    public class UIHoverHandlerRaycast : IUIHoverHandler, IDisposable
    {
        private Graphic m_PanelInput;
        private Canvas m_PanelInputCanvas;

        private RectTransform m_RectTransform;

        private List<GameObject> m_IgnoreObjects;

        private bool m_Hovered;
        public bool Hovered => m_Hovered;

        public event Action OnHoverStart;

        public event Action OnHoverEnd;

        private bool m_HoverInRect;
        public bool HoverInRect => m_HoverInRect;

        public event Action OnHoverInRectEnter;

        public event Action OnHoverInRectExit;

        private Vector2 m_PointerLocalPosition;
        public Vector2 PointerLocalPosition => m_PointerLocalPosition;

        public event Action<Vector2> OnPointerMoved;

        public event Action<PointerEventData> OnPointerDown;

        public event Action<PointerEventData> OnPointerUp;

        private Stopwatch m_Stopwatch = new Stopwatch();
        public TimeSpan HoverElapsed => m_Stopwatch.Elapsed;

        public bool HandleEnabled { get; set; } = true;

        private EventTrigger m_EventTrigger;
        private UpdateMonitor m_UpdateMonitor;

        public UIHoverHandlerRaycast(Graphic input, List<GameObject> ignore = null)
        {
            m_PanelInput = input;
            m_PanelInputCanvas = m_PanelInput.canvas;
            m_RectTransform = m_PanelInput.transform as RectTransform;

            m_IgnoreObjects = ignore ?? new List<GameObject>();

            // Setup EventTrigger
            m_EventTrigger = m_PanelInput.GetComponent<EventTrigger>();
            if (m_EventTrigger == null)
            {
                m_EventTrigger = m_PanelInput.gameObject.AddComponent<EventTrigger>();
            }

            AddEventTrigger(EventTriggerType.PointerDown, data => OnPointerDown?.Invoke(data));
            AddEventTrigger(EventTriggerType.PointerUp, data => OnPointerUp?.Invoke(data));

            // Setup Update monitoring
            m_UpdateMonitor = m_PanelInput.GetComponent<UpdateMonitor>();
            if (m_UpdateMonitor == null)
            {
                m_UpdateMonitor = m_PanelInput.gameObject.AddComponent<UpdateMonitor>();
            }
            m_UpdateMonitor.OnUpdate += HandleUpdate;

            // Setup event handlers
            OnHoverStart += () => m_Stopwatch.Start();
            OnHoverEnd += () => m_Stopwatch.Reset();
            OnPointerMoved += _ => m_Stopwatch.Restart();
        }

        private void AddEventTrigger(EventTriggerType type, Action<PointerEventData> callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener((data) => callback((PointerEventData)data));
            m_EventTrigger.triggers.Add(entry);
        }

        private void HandleUpdate()
        {
            if (m_PanelInputCanvas.enabled && HandleEnabled)
            {
                Raycast();
            }
        }

        public void Dispose()
        {
            if (m_UpdateMonitor != null)
            {
                m_UpdateMonitor.OnUpdate -= HandleUpdate;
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

        private List<RaycastResult> m_ResultBuffer = new List<RaycastResult>(5);

        private void Raycast()
        {
            if (!UniEventSystemGetter.TryGetInstance(out var system))
            {
                return;
            }

            if (!system.CheckCursolPositionIsInside())
            {
                SetHovered(false);
                SetHoverInRect(false);
                return;
            }

            var results = system.UpdateRaycastData();

            m_ResultBuffer.Clear();

            for (int i = 0; i < results.Count(); i++)
            {
                if (!m_IgnoreObjects.Contains(results[i].gameObject))
                {
                    m_ResultBuffer.Add(results[i]);
                }
            }

            if (m_ResultBuffer.Count() == 0)
            {
                SetHovered(false);
                SetHoverInRect(false);
                return;
            }

            var target = m_ResultBuffer[0];

            if (target.isValid)
            {
                if (target.gameObject == m_PanelInput.gameObject)
                {
                    SetHovered(true);
                }
                else
                {
                    SetHovered(false);
                }

                if (m_RectTransform == null) { return; }

                Vector2 newPosition;
                switch (m_PanelInputCanvas.renderMode)
                {
                    case RenderMode.ScreenSpaceOverlay:
                        newPosition = m_RectTransform.InverseTransformPoint(target.screenPosition);
                        break;

                    case RenderMode.ScreenSpaceCamera:
                        newPosition = m_RectTransform.InverseTransformPoint(target.worldPosition);
                        break;

                    case RenderMode.WorldSpace:
                        newPosition = m_RectTransform.InverseTransformPoint(target.worldPosition);
                        break;

                    default:
                        return;
                }
                SetPointerPosition(newPosition);
            }
            else
            {
                SetHovered(false);
            }

            if (m_RectTransform.rect.Contains(m_PointerLocalPosition))
            {
                SetHoverInRect(true);
            }
            else
            {
                SetHoverInRect(false);
            }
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

        private void SetPointerPosition(Vector2 value)
        {
            if (m_PointerLocalPosition == value) return;
            m_PointerLocalPosition = value;
            OnPointerMoved?.Invoke(value);
        }

        private class UpdateMonitor : MonoBehaviour
        {
            public event Action OnUpdate;

            private void Update()
            {
                OnUpdate?.Invoke();
            }
        }
    }
}