using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill.Popup
{
    // UI
    public abstract class UniPopupItem<T> : AccessibleObjectAccessor<T>
        where T : IUniPopupItem
    {
        public static void Close()
        {
            if (!IsValid) { return; }

            Instance.Close();
        }
    }
}