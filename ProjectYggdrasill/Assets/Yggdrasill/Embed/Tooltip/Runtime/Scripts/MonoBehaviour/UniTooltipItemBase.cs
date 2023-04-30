using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yggdrasill.Popup;

namespace Yggdrasill.Tooltip
{
    public abstract class UniTooltipItemBase : UniPopupTextItemBase, IUniPopupTextItem
    {
        protected override void OnEnable()
        {
            base.OnEnable();

            AccessibleObjectHolder<IUniPopupTextItem>.SetInstance(this);
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            AccessibleObjectHolder<IUniPopupTextItem>.RemoveInstance(this);
        }
    }
}