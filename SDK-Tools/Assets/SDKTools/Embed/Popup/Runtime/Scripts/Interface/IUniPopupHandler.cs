using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace SDKTools.Popup
{
    public interface IUniPopupHandler
    {
        void OnHandleLost(IUniPopupItem item);
    }
}
