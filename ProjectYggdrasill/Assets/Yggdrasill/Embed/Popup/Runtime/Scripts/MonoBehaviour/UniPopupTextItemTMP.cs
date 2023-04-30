using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Yggdrasill.Popup
{
    public class UniPopupTextItemTMP : UniPopupTextItemBase
    {
        #region Inspector

        [Header("UniPopupTextItemTMP")]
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