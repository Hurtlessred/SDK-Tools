using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yggdrasill.Popup;

namespace Yggdrasill.Tooltip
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