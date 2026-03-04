using UnityEngine;
using UnityEngine.UI;

namespace SDKTools.Tooltip
{
    public class UniTooltipItemUGUI : UniTooltipItemBase
    {
        [SerializeField]
        private Text m_Text = default;

        public override string Text
        {
            get => m_Text.text;
            set => m_Text.text = value;
        }
    }
}