using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
{
    public interface IUIHoverHandler
    {
        bool Hovered { get; }

        IObservable<bool> OnHoverStart { get; }
        IObservable<bool> OnHoverEnd { get; }

        bool HoverInRect { get; }

        IObservable<bool> OnHoverInRectEnter { get; }
        IObservable<bool> OnHoverInRectExit { get; }

        bool HandleEnabled { get; set; }
    }
}