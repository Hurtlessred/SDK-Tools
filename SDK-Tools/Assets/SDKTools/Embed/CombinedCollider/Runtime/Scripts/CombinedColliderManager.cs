using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.CombinedCollider
{
    public class CombinedColliderManager : MonoBehaviour, ICombinedColliderManager
    {
		// ISimpleRegistry<ICombinedColliderManageable>
		bool ISimpleRegistry<ICombinedColliderManageable>.RequestRegister(ICombinedColliderManageable registerable)
        {
            return m_CombinedColliders.Add(registerable);
        }

        bool ISimpleRegistry<ICombinedColliderManageable>.RequestUnregister(ICombinedColliderManageable registerable)
        {
            return m_CombinedColliders.Remove(registerable);
        }

        // Member
        private HashSet<ICombinedColliderManageable> m_CombinedColliders = new HashSet<ICombinedColliderManageable>();

        private void OnEnable()
        {
            if (!CombinedColliderManagerSetter.TrySetInstance(this))
            {
                Debug.LogError($"{nameof(CombinedColliderManager)} : Failed to set instance", this);
            }
        }

        private void OnDisable()
        {
            if (!CombinedColliderManagerSetter.TryRemoveInstance(this))
            {
                Debug.LogError($"{nameof(CombinedColliderManager)} : Failed to remove instance", this);
            }
        }

        private void OnDestroy()
        {
            if (m_CombinedColliders.Count > 0)
            {
                Debug.LogWarning($"{m_CombinedColliders.Count} of CombinedCollider not finalized", this);

                //foreach (var cc in m_CombinedColliders)
                //{
                //    if (cc == null) { continue; }

                //    Debug.LogWarning($"{cc.name}", cc);
                //}
            }
        }

        private void FixedUpdate()
        {
            foreach (var manageable in m_CombinedColliders)
            {
                manageable.UpdateRigidbodyStatus();
            }

            foreach (var manageable in m_CombinedColliders)
            {
                manageable.UpdateAllColliderStatus();
            }

            foreach (var manageable in m_CombinedColliders)
            {
                manageable.UpdateAllTrigerIntersection();
            }
        }
    }
}
