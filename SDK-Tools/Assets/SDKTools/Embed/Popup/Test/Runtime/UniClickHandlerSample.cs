using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools.Sample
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
            m_ClickHandler = new UIClickHandler(this);
        }

        private void Start()
        {
            m_ClickHandler.OnClicked += (x) => Debug.Log($"OnClicked : {x}");
            m_ClickHandler.OnSingleClicked += (x) => Debug.Log($"OnSingleClicked : {x}");
            m_ClickHandler.OnDoubleClicked += (x) => Debug.Log($"OnDoubleClicked : {x}");
            m_ClickHandler.OnInitializePotentialDrag += (x) => Debug.Log($"OnInitializePotentialDrag : {x}");
            m_ClickHandler.OnBiginDrag += (x) => Debug.Log($"OnBiginDrag : {x}");
            m_ClickHandler.OnEndDrag += (x) => Debug.Log($"OnEndDrag : {x}");
        }

        private void OnDestroy()
        {
            m_ClickHandler?.Dispose();
        }
    }
}