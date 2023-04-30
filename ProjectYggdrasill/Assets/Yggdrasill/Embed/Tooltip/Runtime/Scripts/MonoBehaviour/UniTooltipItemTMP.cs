using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Yggdrasill.Popup;

namespace Yggdrasill.Tooltip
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