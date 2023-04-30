using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Yggdrasill
{
    public class RaycastTest : UIBehaviour
    {
        [SerializeField]
        private bool m_Hovered;

        private RaycastObserver m_RaycastObserver;

        protected override void Awake()
        {
            m_RaycastObserver = new RaycastObserver(this);

            m_RaycastObserver.OnHoveredChanged.Subscribe(x => m_Hovered = x).AddTo(this);

            m_RaycastObserver.OnHoverStart.Subscribe(_ => Debug.Log($"HoverStarted : {gameObject.name}")).AddTo(this);
            m_RaycastObserver.OnHoverEnd.Subscribe(_ => Debug.Log($"HoverEnded : {gameObject.name}")).AddTo(this);

            m_RaycastObserver.OnPointerDown.Subscribe(_ => Debug.Log($"OnPointerDown : {gameObject.name}")).AddTo(this);
            m_RaycastObserver.OnPointerUp.Subscribe(_ => Debug.Log($"OnPointerUp : {gameObject.name}")).AddTo(this);
        }
    }
}