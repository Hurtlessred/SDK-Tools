using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill.Popup
{
    public abstract class UniPopupTextItemBase : UniPopupItemBase, IUniPopupTextItem
    {
        public abstract string Text { get; set; }
    }
}