using SDKTools.Popup;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Tooltip
{
    public static class UniTooltipItem
    {
        public interface IObserver : StaticHolder<IUniPopupTextItem>.IObserver { }

        public static bool HasInstance => StaticHolder<IUniPopupTextItem>.HasInstance;

        public static Action<IUniPopupTextItem> InstanceRegistered => StaticHolder<IUniPopupTextItem>.InstanceRegistered;
        public static Action<IUniPopupTextItem> InstanceUnregistered = StaticHolder<IUniPopupTextItem>.InstanceUnregistered;

        public static bool TrySetInstance(IUniPopupTextItem system)
        {
            return StaticHolder<IUniPopupTextItem>.TrySetInstance(system);
        }

        public static bool TryRemoveInstance(IUniPopupTextItem system)
        {
            return StaticHolder<IUniPopupTextItem>.TryRemoveInstance(system);
        }

        public static void ResetInstance()
        {
            StaticHolder<IUniPopupTextItem>.ResetInstance();
        }

        public static bool TryGetInstance(out IUniPopupTextItem system)
        {
            return StaticHolder<IUniPopupTextItem>.TryGetInstance(out system);
        }

        public static void Observe(IObserver observer)
        {
            StaticHolder<IUniPopupTextItem>.Observe(observer);
        }

        public static void Unobserve(IObserver observer)
        {
            StaticHolder<IUniPopupTextItem>.Unobserve(observer);
        }
    }
}
