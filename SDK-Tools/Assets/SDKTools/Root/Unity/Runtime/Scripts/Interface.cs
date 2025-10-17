using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public interface IUniEventSystem
    {
        IReadOnlyList<RaycastResult> UpdateRaycastData();

        bool CheckCursolPositionIsInside();
    }

    public interface IUIClickHandler
    {
        IObservable<PointerEventData> OnClicked { get; }

        IObservable<PointerEventData> OnSingleClicked { get; }

        IObservable<PointerEventData> OnDoubleClicked { get; }
    }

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
