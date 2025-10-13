using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SDKTools.Popup;

namespace SDKTools.Tooltip
{
    public abstract class UniTooltipItemBase : UniPopupTextItemBase, IUniPopupTextItem
    {
        protected override void OnEnable()
        {
            base.OnEnable();

			UniTooltipItem.TrySetInstance(this);
        }

        protected override void OnDisable()
        {
            base.OnDisable();

			UniTooltipItem.TryRemoveInstance(this);
        }
    }
}