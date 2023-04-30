using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Yggdrasill
{
    public class UIClickHandler : IUIClickHandler, IDisposable
    {
        public enum EClickType
        {
            Single,
            Double,
        }

        private IObservable<PointerEventData> m_ClickStream;
        public IObservable<PointerEventData> OnClicked => m_ClickStream;

        public IObservable<PointerEventData> OnInitializePotentialDrag => m_UIBehaviour.OnInitializePotentialDragAsObservable();
        public IObservable<PointerEventData> OnBiginDrag => m_UIBehaviour.OnBeginDragAsObservable();
        public IObservable<PointerEventData> OnDrag => m_UIBehaviour.OnDragAsObservable();
        public IObservable<PointerEventData> OnEndDrag => m_UIBehaviour.OnEndDragAsObservable();

        private readonly Subject<PointerEventData> m_SingleClicked = new Subject<PointerEventData>();
        public IObservable<PointerEventData> OnSingleClicked => m_SingleClicked;

        private readonly Subject<PointerEventData> m_DoubleClicked = new Subject<PointerEventData>();
        public IObservable<PointerEventData> OnDoubleClicked => m_DoubleClicked;

        private CompositeDisposable m_Disposables = new CompositeDisposable();

        private bool m_Wating = false;
        private bool m_Dragged = false;

        private UIBehaviour m_UIBehaviour;
        private TimeSpan Interval { get; set; }

        public UIClickHandler(UIBehaviour ui, TimeSpan interval)
        {
            m_UIBehaviour = ui;

            Interval = interval;

            m_ClickStream = m_UIBehaviour
                .OnPointerClickAsObservable()
                .Where(_ => !CheckDragged())
                .Share();

            m_ClickStream
                .Where(x => !m_Wating)
                .Subscribe(x => WaitSecondClick(x))
                .AddTo(m_Disposables);

            m_UIBehaviour
                .OnBeginDragAsObservable()
                //.Do(_ => Debug.Log($"OnBeginDragAsObservable"))
                .Subscribe(_ => m_Dragged = true)
                .AddTo(m_Disposables);

            // Hack : I'm not sure but it is need to work OnBeginDragAsObservable
            m_UIBehaviour
                .OnDragAsObservable()
                //.Do(_ => Debug.Log($"OnDragAsObservable"))
                .Subscribe(/*_ => m_Dragged = true*/)
                .AddTo(m_Disposables);

            m_UIBehaviour
                .OnEndDragAsObservable()
                //.Do(_ => Debug.Log($"OnEndDragAsObservable"))
                .Subscribe(/*_ => m_Dragged = true*/)
                .AddTo(m_Disposables);
        }

        public UIClickHandler(UIBehaviour ui) : this(ui, TimeSpan.FromMilliseconds(250f))
        {            
        }

        private void WaitSecondClick(PointerEventData data)
        {
            m_Wating = true;

            var streamTimeout = Observable.Timer(Interval).Select(_ => (EClickType.Single, data)).First();
            var streamSecondClick = m_ClickStream.Where(x => x.button == data.button).Select(x => (EClickType.Double, x)).First();

            Observable
                .Amb(streamTimeout, streamSecondClick)
                .First()
                .Subscribe(x => Clicked(x.Item1, x.Item2))
                .AddTo(m_Disposables);
        }

        private bool CheckDragged()
        {
            var dragged = m_Dragged;
            m_Dragged = false;
            //Debug.Log($"CheckDragged : {dragged}");
            return dragged;
        }

        private void Clicked(EClickType type, PointerEventData data)
        {
            switch (type)
            {
                case EClickType.Single:
                    m_SingleClicked.OnNext(data);
                    break;

                case EClickType.Double:
                    m_DoubleClicked.OnNext(data);
                    break;
            }

            m_Wating = false;
        }

        public void Dispose()
        {
            m_Disposables.Dispose();
        }
    }
}