using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill.Popup
{
    public interface IUniPopupHandler
    {
        void OnHandleLost(IUniPopupItem item);
    }
}
