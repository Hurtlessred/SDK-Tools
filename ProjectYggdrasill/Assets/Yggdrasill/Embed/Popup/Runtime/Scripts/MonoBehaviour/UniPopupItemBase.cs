using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Yggdrasill.Popup
{
    public abstract class UniPopupItemBase : UIBehaviour, IUniPopupItem
    {
        #region Inspector

        [Header(nameof(UniPopupItemBase))]
        [SerializeField]
        private Canvas m_PopupTarget = default;

        private RectTransform PopupRectTransform => transform as RectTransform;

        [SerializeField]
        private RectTransform m_PopupLimitation = default;

        #endregion Inspector

        public bool IsOpened => m_PopupTarget.enabled;

        private IUniPopupHandler m_CurrentHandler = default;

        protected override void Awake()
        {
            base.Awake();

            Close();
        }

        public void Open(IUniPopupHandler handler)
        {
            if (m_CurrentHandler != null && m_CurrentHandler != handler)
            {
                m_CurrentHandler.OnHandleLost(this);
            }

            m_CurrentHandler = handler;

            m_PopupTarget.enabled = true;
        }

        public void Open(IUniPopupHandler handler, Vector2 position)
        {
            Open(handler);

            if (m_PopupLimitation == null)
            {
                MoveToCursor(position);
            }
            else
            {
                MoveToCursorLimited(position);
            }
        }

        private void CloseInternal()
        {
            m_PopupTarget.enabled = false;
        }

        public void Close(IUniPopupHandler handler)
        {
            if (m_CurrentHandler == handler)
            {
                m_CurrentHandler = null;

                CloseInternal();
            }
        }

        public void Close()
        {
            if (m_CurrentHandler != null)
            {
                m_CurrentHandler.OnHandleLost(this);
            }

            CloseInternal();
        }

        public void Switch(IUniPopupHandler handler, Vector2 position)
        {
            if (IsOpened)
            {
                Close(handler);
            }
            else
            {
                Open(handler, position);
            }
        }

        public void Switch(IUniPopupHandler handler)
        {
            if (IsOpened)
            {
                Close(handler);
            }
            else
            {
                Open(handler);
            }
        }

        public bool CheckInside(RaycastResult target)
        {
            Vector2 local;

            switch (m_PopupTarget.renderMode)
            {
                case RenderMode.ScreenSpaceOverlay:
                    local = PopupRectTransform.InverseTransformPoint(target.screenPosition);
                    break;

                case RenderMode.ScreenSpaceCamera:
                    local = PopupRectTransform.InverseTransformPoint(target.worldPosition);
                    break;

                case RenderMode.WorldSpace:
                    local = PopupRectTransform.InverseTransformPoint(target.worldPosition);
                    break;

                default:
                    throw new InvalidProgramException();
            }

            return PopupRectTransform.rect.Contains(local);
        }

        private void MoveToCursor(Vector2 position)
        {
            m_PopupTarget.transform.localPosition = position;
        }

        private void MoveToCursorLimited(Vector2 position)
        {
            if (m_PopupLimitation == null)
            {
                Debug.LogWarning($"m_PopupLimitation is null");
                return;
            }

            Vector2 localPoint = m_PopupLimitation.InverseTransformPoint(position);
            Rect rect = m_PopupLimitation.rect;
                        
            Vector2 pivot = PopupRectTransform.pivot;
            Vector2 diagonal = PopupRectTransform.rect.size; // * new Vector2(1,-1);

            // Debug.Log($"Pointed : Point [{position}] / Rect[{rect}] / Pivot[{pivot}] / Diagonal[{diagonal}]");
            
            localPoint.x = Mathf.Clamp(localPoint.x, rect.x + diagonal.x * pivot.x, rect.x + rect.size.x - diagonal.x * (1 - pivot.x));
            localPoint.y = Mathf.Clamp(localPoint.y, rect.y + diagonal.y * pivot.y, rect.y + rect.size.y - diagonal.y * (1 - pivot.y));

            Vector2 limited = m_PopupLimitation.TransformPoint(localPoint);

            // Debug.LogWarning($"Limited [{limited}] / Local [{localPoint}] / Diagonal [{diagonal}]");

            m_PopupTarget.transform.position = limited;
        }
    }
}
