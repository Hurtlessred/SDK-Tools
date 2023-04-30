using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Yggdrasill.Extensions;

#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Yggdrasill
{
    public class UniEventSystemInstance : AccessibleMonoBehaviour, IUniEventSystem
    {
        public override void OnBrake()
        {
        }

        #region Inspector

        [SerializeField]
        private EventSystem m_EventSystem = default;

        public EventSystem EventSystem => m_EventSystem;

        [SerializeField]
        private RectTransform m_RectWindow = default;

        [SerializeField, ReadOnly]
        private GameObject m_SelectedGameObject = default;

        #endregion

        private List<RaycastResult> m_RaycastResults = new List<RaycastResult>();

        private PointerEventData m_Data;
        private bool m_Done = false;

        [SerializeField, ReadOnly]
        private Vector2 m_CursolPositionLocal = default;

        [SerializeField, ReadOnly]
        private bool m_CursolPositionIsInside = false;

        protected virtual void Awake()
        {
            if (m_EventSystem == null)
            {
                m_EventSystem = EventSystem.current;
            }

            m_Data = new PointerEventData(m_EventSystem);
        }

        protected virtual void OnEnable()
        {
            SetInstance<IUniEventSystem>(this);
        }

        protected virtual void OnDisable()
        {
            RemoveInstance<IUniEventSystem>(this);
        }

        protected virtual void Update()
        {
            m_SelectedGameObject = m_EventSystem.currentSelectedGameObject;
        }

        protected virtual void LateUpdate()
        {
            m_Done = false;
        }

        protected virtual void Raycast()
        {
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

            m_Data.position = position;
            m_CursolPositionLocal = m_RectWindow.InverseTransformPoint(position);
            m_CursolPositionIsInside = m_RectWindow.rect.Contains(m_CursolPositionLocal);

            m_EventSystem.RaycastAll(m_Data, m_RaycastResults);
        }

        protected void RaycastOnce()
        {
            if (m_Done) { return; }

            Raycast();
            m_Done = true;
        }

        public IReadOnlyList<RaycastResult> UpdateRaycastData()
        {
            RaycastOnce();

            return m_RaycastResults;
        }

        public bool CheckCursolPositionIsInside()
        {
            RaycastOnce();

            return m_CursolPositionIsInside;
        }
    }
}