using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SDKTools.Popup;

namespace SDKTools.Tooltip
{
    public sealed class UniTooltipItem : UniPopupItem<IUniPopupTextItem>
    {
        public static void SetText(string text)
        {
            if (!IsValid) { return; }

            Instance.Text = text;
        }
    }
}
