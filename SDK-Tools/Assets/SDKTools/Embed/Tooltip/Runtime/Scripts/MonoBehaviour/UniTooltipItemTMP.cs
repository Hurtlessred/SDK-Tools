using TMPro;
using UnityEngine;

namespace SDKTools.Tooltip
{
    public class UniTooltipItemTMP : UniTooltipItemBase
    {
        #region Inspector

        [Header(nameof(UniTooltipItemTMP))]
        [SerializeField]
        private TextMeshProUGUI m_Text = default;

        #endregion Inspector

        public override string Text
        {
            get => m_Text.text;
            set => m_Text.text = value;
        }
    }
}