using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill.Popup
{
    public class UniPopupTextItemUGUI : UniPopupTextItemBase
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