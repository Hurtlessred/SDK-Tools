using System;
using System.Linq;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Yggdrasill.Popup
{
    public abstract class UniPopupHoverHandlerBase<TPopup> : MonoBehaviour, IUniPopupHandler
        where TPopup : IUniPopupItem
    {
        #region Abstract

        public abstract TPopup UniPopupItem { get; }

        public abstract Graphic PanelInput { get; }

        public abstract TimeSpan Interval { get; }

        public abstract bool FollowCursor { get; }

        #endregion Abstract

        private UIHoverHandlerRaycast m_UIHoverHandler;

        private readonly Subject<TPopup> m_PopupOpening = new Subject<TPopup>();
        public IObservable<TPopup> OnPopupOpening => m_PopupOpening;

        public bool HandleEnabled { get; set; } = true;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        protected void Initialize()
        {
            // UnityEngine.Debug.Log("UniPopupHoverHandlerBase.Initialize", this);

            if (m_UIHoverHandler == null)
            {
                m_UIHoverHandler = new UIHoverHandlerRaycast(PanelInput);
            }

            m_Handler.Reset();

            m_UIHoverHandler.OnHoverStart
                .Where(_ => HandleEnabled)
                .Where(_ => UniPopupItem != null)
                //.Do(_ => UnityEngine.Debug.Log($"m_UIHoverHandler.OnHoverStart", this))
                .Subscribe(x => EnableHandler())
                .AddTo(m_Handler.Disposer);

            m_UIHoverHandler.OnPointerMoved
                .Where(_ => UniPopupItem != null)
                .Where(_ => UniPopupItem.IsOpened)
                //.Do(_ => UnityEngine.Debug.Log($"m_UIHoverHandler.OnPointerMoved", this))
                .Subscribe(x => UniPopupItem.Close(this))
                .AddTo(m_Handler.Disposer);

            m_UIHoverHandler.OnHoverEnd
                .Where(_ => UniPopupItem != null)
                //.Do(_ => UnityEngine.Debug.Log($"m_UIHoverHandler.OnHoverEnd", this))
                .Subscribe(x => CloseAndDisable())
                .AddTo(m_Handler.Disposer);
        }

        protected void Terminate()
        {
            m_Handler.DisposeAll();

            CloseAndDisable();
        }

        private readonly DisposableHandler m_HandlerHover = new DisposableHandler();

        private void EnableHandler()
        {
            if (UniPopupItem == null)
            {
                UnityEngine.Debug.LogWarning($"Target popup is null", this);
                return;
            }

            // UnityEngine.Debug.Log($"UniPopupHoverHandlerBase.Enable", this);

            m_HandlerHover.Reset();

            this.UpdateAsObservable()
                .Where(_ => !UniPopupItem.IsOpened)
                //.Do(_ => UnityEngine.Debug.Log($"m_UIHoverHandler : HoverElapsed : {m_UIHoverHandler.HoverElapsed} > Interval : {Interval}", this))
                .Where(_ => m_UIHoverHandler.HoverElapsed > Interval)
                .Subscribe(async _ => await OpenItemAsync())
                .AddTo(m_HandlerHover.Disposer);
        }

        private async UniTask OpenItemAsync()
        {
            m_PopupOpening.OnNext(UniPopupItem);

            await UniTask.Yield();

            Vector2 position;

#if UNITY_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                position = Mouse.current.position.ReadValue();
            }
            else
            {
                throw new InvalidOperationException();
            }
#else
            position = Input.mousePosition;
#endif

            if (FollowCursor)
            {
                UniPopupItem.Open(this, position);
            }
            else
            {
                UniPopupItem.Open(this);
            }
        }

        private void DisableHandler()
        {
            // UnityEngine.Debug.Log($"m_UIHoverHandler.Disable");

            m_HandlerHover.DisposeAll();
        }

        private void CloseAndDisable()
        {
            DisableHandler();

            if (UniPopupItem == null)
            {
                UnityEngine.Debug.LogWarning($"Target popup is null", this);
                return;
            }

            UniPopupItem.Close(this);
        }

        public virtual void OnHandleLost(IUniPopupItem item)
        {
            DisableHandler();
        }
    }
}