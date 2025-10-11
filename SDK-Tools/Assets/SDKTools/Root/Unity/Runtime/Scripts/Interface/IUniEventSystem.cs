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
}