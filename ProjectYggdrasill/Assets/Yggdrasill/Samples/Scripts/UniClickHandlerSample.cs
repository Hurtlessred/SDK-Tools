using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Yggdrasill.Sample
{
    public class UniClickHandlerSample : MonoBehaviour
    {
        #region

        [SerializeField]
        private UIBehaviour m_UIBehaviour = default;

        #endregion

        private UIClickHandler m_ClickHandler;

        private void Awake()
        {
            m_ClickHandler = new UIClickHandler(m_UIBehaviour);
        }

        private void Start()
        {
            m_ClickHandler.OnClicked.Subscribe(x => Debug.Log($"OnClicked : {x}")).AddTo(this);

            m_ClickHandler.OnSingleClicked.Subscribe(x => Debug.Log($"OnSingleClicked : {x}")).AddTo(this);

            m_ClickHandler.OnDoubleClicked.Subscribe(x => Debug.Log($"OnDoubleClicked : {x}")).AddTo(this);

            m_ClickHandler.OnInitializePotentialDrag.Subscribe(x => Debug.Log($"OnInitializePotentialDrag : {x}")).AddTo(this);

            m_ClickHandler.OnBiginDrag.Subscribe(x => Debug.Log($"OnBiginDrag : {x}")).AddTo(this);

            m_ClickHandler.OnEndDrag.Subscribe(x => Debug.Log($"OnEndDrag : {x}")).AddTo(this);
        }
    }
}