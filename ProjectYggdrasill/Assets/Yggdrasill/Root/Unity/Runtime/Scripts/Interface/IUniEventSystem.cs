using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Yggdrasill
{
    public interface IUniEventSystem
    {
        IReadOnlyList<RaycastResult> UpdateRaycastData();

        bool CheckCursolPositionIsInside();
    }
}