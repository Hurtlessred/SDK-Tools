using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public interface IUIClickHandler
    {
        IObservable<PointerEventData> OnClicked { get; }

        IObservable<PointerEventData> OnSingleClicked { get; }

        IObservable<PointerEventData> OnDoubleClicked { get; }
    }
}