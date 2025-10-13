using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public class RaycastObserver : IDisposable
    {
        private GameObject m_GameObject;

        private readonly ReactiveProperty<bool> m_Hovered = new ReactiveProperty<bool>(false);
        public bool Hovered => m_Hovered.Value;
        public IObservable<bool> OnHoveredChanged => m_Hovered;

        public IObservable<bool> OnHoverStart => m_Hovered.Where(x => x == true);
        public IObservable<bool> OnHoverEnd => m_Hovered.Where(x => x == false);

        private readonly ReactiveProperty<Vector3> m_PointerPosition = new ReactiveProperty<Vector3>();
        public IObservable<Vector3> OnPointerMoved => m_PointerPosition;

        private readonly Subject<PointerEventData> m_PointerDown = new Subject<PointerEventData>();
        public IObservable<PointerEventData> OnPointerDown => m_PointerDown;

        private readonly Subject<PointerEventData> m_PointerUp = new Subject<PointerEventData>();
        public IObservable<PointerEventData> OnPointerUp => m_PointerUp;

        private readonly Stopwatch m_Stopwatch = new Stopwatch();
        public TimeSpan HoverElapsed => m_Stopwatch.Elapsed;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        public RaycastObserver(GameObject obj)
        {
            m_Handler.Reset();

            m_GameObject = obj;

            obj.UpdateAsObservable().Subscribe(_ => Observe()).AddTo(m_Handler.Disposer);
            obj.OnDisableAsObservable().Subscribe(_ => NoHit()).AddTo(m_Handler.Disposer);
        }

        public RaycastObserver(UIBehaviour behaviour)
        {
            m_Handler.Reset();

            m_GameObject = behaviour.gameObject;

            behaviour.UpdateAsObservable().Subscribe(_ => Observe()).AddTo(m_Handler.Disposer);
            behaviour.OnDisableAsObservable().Subscribe(_ => NoHit()).AddTo(m_Handler.Disposer);

            behaviour.OnPointerDownAsObservable().Where(_ => Hovered).Subscribe(m_PointerDown).AddTo(m_Handler.Disposer);
            behaviour.OnPointerUpAsObservable().Where(_ => Hovered).Subscribe(m_PointerUp).AddTo(m_Handler.Disposer);
        }

        private void Observe()
        {
			if (!UniEventSystem.TryGetInstance(out var system))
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
            if (m_Hovered.Value == false)
            {
                m_Hovered.Value = true;
                m_Stopwatch.Start();
            }

            if (m_PointerPosition.Value != Input.mousePosition)
            {
                m_Stopwatch.Restart();
                m_PointerPosition.Value = Input.mousePosition;
            }
        }

        private void NoHit()
        {
            if (m_Hovered.Value == true)
            {
                m_Hovered.Value = false;
                m_Stopwatch.Stop();
            }
        }

        public void Dispose()
        {
            m_Handler.DisposeAll();
        }
    }
}