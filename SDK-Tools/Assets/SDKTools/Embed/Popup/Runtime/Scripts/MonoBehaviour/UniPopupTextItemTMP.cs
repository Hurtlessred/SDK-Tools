using TMPro;
using UnityEngine;

namespace SDKTools.Popup
{
    public class UniPopupTextItemTMP : UniPopupTextItemBase
    {
        #region Inspector

        [Header(nameof(UniPopupTextItemTMP))]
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