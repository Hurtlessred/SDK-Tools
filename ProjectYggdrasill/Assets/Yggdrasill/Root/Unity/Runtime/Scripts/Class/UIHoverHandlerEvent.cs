using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yggdrasill
{
    public class UIHoverHandlerEvent : IUIHoverHandler, IDisposable
    {
        private UIBehaviour m_PanelInput;

        private ReactiveProperty<bool> m_Hovered = new ReactiveProperty<bool>();
        public bool Hovered => m_Hovered.Value;

        public IObservable<bool> OnHoverStart => m_Hovered.Where(x => x == true);
        public IObservable<bool> OnHoverEnd => m_Hovered.Where(x => x == false);

        private ReactiveProperty<bool> m_HoverInRect = new ReactiveProperty<bool>();
        public bool HoverInRect => m_HoverInRect.Value;

        public IObservable<bool> OnHoverInRectEnter => m_HoverInRect.Where(x => x == true);
        public IObservable<bool> OnHoverInRectExit => m_HoverInRect.Where(x => x == false);

        public bool HandleEnabled { get; set; } = true;

        private CompositeDisposableHandler<object> m_Handler = new CompositeDisposableHandler<object>();

        public UIHoverHandlerEvent(UIBehaviour input)
        {
            var disposer = m_Handler.Reset(this);

            m_PanelInput = input;

            m_PanelInput
                .OnPointerEnterAsObservable()
                .Where(_ => HandleEnabled)
                .Subscribe(_ => m_Hovered.Value = true)
                .AddTo(disposer);

            m_PanelInput
                .OnPointerExitAsObservable()
                .Subscribe(_ => m_Hovered.Value = false)
                .AddTo(disposer);

            m_PanelInput
                .OnDisableAsObservable()
                .Subscribe(_ => m_Hovered.Value = false)
                .AddTo(disposer);

            m_PanelInput
                .OnPointerEnterAsObservable()
                .Where(_ => HandleEnabled)
                .Subscribe(_ => m_HoverInRect.Value = true)
                .AddTo(disposer);

            m_PanelInput
                .OnPointerExitAsObservable()
                .Subscribe(_ => m_HoverInRect.Value = false)
                .AddTo(disposer);

            m_PanelInput
                .OnDisableAsObservable()
                .Subscribe(_ => m_HoverInRect.Value = false)
                .AddTo(disposer);
        }

        public void Dispose()
        {
            m_Handler.DisposeAll();
        }
    }
}