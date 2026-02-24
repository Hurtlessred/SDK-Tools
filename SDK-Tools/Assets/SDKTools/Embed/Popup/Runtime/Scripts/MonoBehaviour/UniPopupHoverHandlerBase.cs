using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SDKTools.Popup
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

        public event Action<TPopup> OnPopupOpening;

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

            m_UIHoverHandler.OnHoverStart += HandleHoverStart;
            m_UIHoverHandler.OnPointerMoved += HandlePointerMoved;
            m_UIHoverHandler.OnHoverEnd += HandleHoverEnd;
        }

        protected void Terminate()
        {
            if (m_UIHoverHandler != null)
            {
                m_UIHoverHandler.OnHoverStart -= HandleHoverStart;
                m_UIHoverHandler.OnPointerMoved -= HandlePointerMoved;
                m_UIHoverHandler.OnHoverEnd -= HandleHoverEnd;
            }

            m_Handler.DisposeAll();

            CloseAndDisable();
        }

        private void HandleHoverStart()
        {
            if (HandleEnabled && UniPopupItem != null)
            {
                EnableHandler();
            }
        }

        private void HandlePointerMoved(Vector2 position)
        {
            if (UniPopupItem != null && UniPopupItem.IsOpened)
            {
                UniPopupItem.Close(this);
            }
        }

        private void HandleHoverEnd()
        {
            if (UniPopupItem != null)
            {
                CloseAndDisable();
            }
        }

        private readonly DisposableHandler m_HandlerHover = new DisposableHandler();
        private bool m_HandlerEnabled = false;

        private void EnableHandler()
        {
            if (UniPopupItem == null)
            {
                UnityEngine.Debug.LogWarning($"Target popup is null", this);
                return;
            }

            // UnityEngine.Debug.Log($"UniPopupHoverHandlerBase.Enable", this);

            m_HandlerHover.Reset();
            m_HandlerEnabled = true;
        }

        private void Update()
        {
            if (m_HandlerEnabled && !UniPopupItem.IsOpened && m_UIHoverHandler.HoverElapsed > Interval)
            {
                StartCoroutine(OpenItemCoroutine());
            }
        }

        private IEnumerator OpenItemCoroutine()
        {
            OnPopupOpening?.Invoke(UniPopupItem);

            yield return null;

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

            m_HandlerEnabled = false;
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