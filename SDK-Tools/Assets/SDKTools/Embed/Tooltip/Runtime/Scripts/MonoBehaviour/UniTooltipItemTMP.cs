using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using SDKTools.Popup;

namespace SDKTools.Tooltip
{
    public class UniTooltipItemTMP : UniTooltipItemBase
    {
        #region Inspector

        [Header(nameof(UniTooltipItemTMP))]
        [SerializeField]
        private TextMeshProUGUI m_Text = default;

        #endregion

        public override string Text
        {
            get => m_Text.text;
            set => m_Text.text = value;
        }
    }
}