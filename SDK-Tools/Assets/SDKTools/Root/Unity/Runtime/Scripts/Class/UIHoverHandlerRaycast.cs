using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using UniRx;
using UniRx.Triggers;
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

        private ReactiveProperty<bool> m_Hovered = new ReactiveProperty<bool>();
        public bool Hovered => m_Hovered.Value;

        public IObservable<bool> OnHoverStart => m_Hovered.SkipLatestValueOnSubscribe().Where(x => x == true);
        public IObservable<bool> OnHoverEnd => m_Hovered.SkipLatestValueOnSubscribe().Where(x => x == false);

        private ReactiveProperty<bool> m_HoverInRect = new ReactiveProperty<bool>();
        public bool HoverInRect => m_HoverInRect.Value;

        public IObservable<bool> OnHoverInRectEnter => m_HoverInRect.SkipLatestValueOnSubscribe().Where(x => x == true);
        public IObservable<bool> OnHoverInRectExit => m_HoverInRect.SkipLatestValueOnSubscribe().Where(x => x == false);

        private ReactiveProperty<Vector2> m_PointerLocalPosition = new ReactiveProperty<Vector2>();
        public Vector2 PointerLocalPosition => m_PointerLocalPosition.Value;
        public IObservable<Vector2> OnPointerMoved => m_PointerLocalPosition.SkipLatestValueOnSubscribe();

        public IObservable<PointerEventData> OnPointerDown => m_PanelInput.OnPointerDownAsObservable();
        public IObservable<PointerEventData> OnPointerUp => m_PanelInput.OnPointerUpAsObservable();

        private Stopwatch m_Stopwatch = new Stopwatch();
        public TimeSpan HoverElapsed => m_Stopwatch.Elapsed;

        public bool HandleEnabled { get; set; } = true;

        private CompositeDisposableHandler<object> m_Handler = new CompositeDisposableHandler<object>();

        public UIHoverHandlerRaycast(Graphic input, List<GameObject> ignore = null)
        {
            var disposer = m_Handler.Reset(this);

            m_PanelInput = input;

            m_PanelInputCanvas = input.canvas;
            m_RectTransform = input.transform as RectTransform;

            if (ignore == null)
            {
                m_IgnoreObjects = new List<GameObject>();
            }
            else
            {
                m_IgnoreObjects = ignore;
            }

            m_PanelInput
                .UpdateAsObservable()
                .Where(_ => m_PanelInputCanvas.enabled && HandleEnabled)
                .Subscribe(_ => Raycast())
                .AddTo(disposer);

            OnHoverStart
                //.Do(_ => UnityEngine.Debug.Log("OnHoverStart"))
                .Subscribe(_ => m_Stopwatch.Start()).AddTo(disposer);

            OnHoverEnd
                //.Do(_ => UnityEngine.Debug.Log("OnHoverEnd"))
                .Subscribe(_ => m_Stopwatch.Reset()).AddTo(disposer);

            OnPointerMoved
                //.Do(_ => UnityEngine.Debug.Log("OnPointerMoved"))
                .Subscribe(_ => m_Stopwatch.Restart()).AddTo(disposer);
        }

        public void Dispose()
        {
            m_Handler.DisposeAll();
        }

        private List<RaycastResult> m_ResultBuffer = new List<RaycastResult>(5);

        private void Raycast()
        {
			if (!UniEventSystem.TryGetInstance(out var system))
			{
				return;
			}

			if (!system.CheckCursolPositionIsInside())
            {
                m_Hovered.Value = false;
                m_HoverInRect.Value = false;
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
                m_Hovered.Value = false;
                m_HoverInRect.Value = false;
                return;
            }

            var target = m_ResultBuffer[0];

            // It makes allocation
            /* 
            var targets = results.Where(x => !m_IgnoreObjects.Contains(x.gameObject));

            if (targets.Count() == 0)
            {
                m_Hovered.Value = false;
                m_HoverInRect.Value = false;
                return;
            }

            var target = targets.First();
            */

            if (target.isValid)
            {
                if (target.gameObject == m_PanelInput.gameObject)
                {
                    m_Hovered.Value = true;
                }
                else
                {
                    m_Hovered.Value = false;
                }

                if (m_RectTransform == null) { return; }

                switch (m_PanelInputCanvas.renderMode)
                {
                    case RenderMode.ScreenSpaceOverlay:
                        m_PointerLocalPosition.Value = m_RectTransform.InverseTransformPoint(target.screenPosition);
                        break;

                    case RenderMode.ScreenSpaceCamera:
                        m_PointerLocalPosition.Value = m_RectTransform.InverseTransformPoint(target.worldPosition);
                        break;

                    case RenderMode.WorldSpace:
                        m_PointerLocalPosition.Value = m_RectTransform.InverseTransformPoint(target.worldPosition);
                        break;

                    default:
                        return;
                }
            }
            else
            {
                m_Hovered.Value = false;
            }

            if (m_RectTransform.rect.Contains(m_PointerLocalPosition.Value))
            {
                m_HoverInRect.Value = true;
            }
            else
            {
                m_HoverInRect.Value = false;
            }
        }
    }
}