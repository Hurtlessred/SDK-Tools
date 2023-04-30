using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yggdrasill.Popup;

namespace Yggdrasill.Tooltip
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
