using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;
using Yggdrasill.Popup;

namespace Yggdrasill.Sample
{
    public class UniWindowTooltipController : MonoBehaviour 
    {
        #region Inspector

        [Header(nameof(UniWindowTooltipController))]
        [SerializeField]
        private UniPopupHoverHandler m_UniWindowUIPopupHoverHandler = default;        

        [SerializeField]
        private Text m_UIText = default;

        [SerializeField]
        private string m_TextTooltip = "Text";

        #endregion Inspector

        private void Start()
        {
            m_UniWindowUIPopupHoverHandler.OnPopupOpening.Subscribe(_ => m_UIText.text = m_TextTooltip);
        }
    }
}
