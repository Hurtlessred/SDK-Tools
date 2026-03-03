using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.CombinedCollider
{
    public interface ICombinedColliderManager : ISimpleRegistry<ICombinedColliderManageable>
    {

    }

    public interface ICombinedColliderManageable : ISimpleRegisterable<ICombinedColliderManager>
    {
        void UpdateRigidbodyStatus();
        void UpdateAllColliderStatus();
        void UpdateAllTrigerIntersection();
    }

    public interface IStatusCollector
    {
        bool TrySetTrigerStatusChanged(ColliderStatus status);
    }

    public interface IColliderStatusManageable
    {
        bool TrySetParent(CombinedCollider cc);

        void UpdateColliderStatus(IStatusCollector collector);
    }
}
