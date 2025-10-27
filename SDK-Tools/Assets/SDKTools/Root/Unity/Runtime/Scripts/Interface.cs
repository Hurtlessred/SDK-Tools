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
        event Action<PointerEventData> OnClicked;

        event Action<PointerEventData> OnSingleClicked;

        event Action<PointerEventData> OnDoubleClicked;
    }

    public interface IUIHoverHandler
    {
        bool Hovered { get; }

        event Action OnHoverStart;
        event Action OnHoverEnd;

        bool HoverInRect { get; }

        event Action OnHoverInRectEnter;
        event Action OnHoverInRectExit;

        bool HandleEnabled { get; set; }
    }
}
