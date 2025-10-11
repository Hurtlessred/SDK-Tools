using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Popup
{
    public interface IUniPopupTextItem : IUniPopupItem
    {
        string Text { get; set; }
    }
}