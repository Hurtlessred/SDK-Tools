using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SDKTools.CombinedCollider
{
    [RequireComponent(typeof(Collider))]
    public class ColliderStatus : MonoBehaviour, IColliderStatusManageable
    {
        // IColliderStatus
        public Collider Collider => m_Collider;

        public CombinedCollider Parent => m_Parent;

        // IColliderStatusManageable
        bool IColliderStatusManageable.TrySetParent(CombinedCollider cc)
        {
            if (m_Parent != null)
            {
                return false;
            }

            m_Parent = cc;
            return true;
        }

        void IColliderStatusManageable.UpdateColliderStatus(IStatusCollector collector)
        {
            using (Utility.RentCopyedCollection(m_TrigerIntersected, out var intersected))
            {
                for (int i = 0; i < intersected.Length; i++)
                {
                    if (intersected[i] == null)
                    {
                        m_TrigerIntersected.Remove(intersected[i]);
                        continue;
                    }

                    if (!m_Trigering.Contains(intersected[i]))
                    {
                        m_TrigerIntersected.Remove(intersected[i]);

                        if (intersected[i].TryGetComponent<ColliderStatus>(out var status))
                        {
                            m_OnTrigerExit.Invoke(status);
                            collector.TrySetTrigerStatusChanged(status);
                        }
                    }
                }
            }

            using (Utility.RentCopyedCollection(m_Trigering, out var trigering))
            {
                for (int i = 0; i < trigering.Length; i++)
                {
                    if (trigering[i] == null)
                    {
                        m_Trigering.Remove(trigering[i]);
                        continue;
                    }

                    if (!m_TrigerIntersected.Contains(trigering[i]))
                    {
                        m_TrigerIntersected.Add(trigering[i]);

                        if (trigering[i].TryGetComponent<ColliderStatus>(out var status))
                        {
                            m_OnTrigerEnter.Invoke(status);
                            collector.TrySetTrigerStatusChanged(status);
                        }
                    }
                }
            }

            m_Trigering.Clear();
        }

        // Member
        [ContextMenu("Break")]
        private void Break()
        { }

        #region Inspector

        [SerializeField]
        private Collider m_Collider;

        [SerializeField]
        private CombinedCollider m_Parent;

        [SerializeField]
        private UnityEvent<ColliderStatus> m_OnTrigerEnter = new UnityEvent<ColliderStatus>();

        public UnityEvent<ColliderStatus> OnTrigerEnter => m_OnTrigerEnter;

        [SerializeField]
        private UnityEvent<ColliderStatus> m_OnTrigerExit = new UnityEvent<ColliderStatus>();

        public UnityEvent<ColliderStatus> OnTrigerExit => m_OnTrigerExit;

        #endregion Inspector

        private HashSet<Collider> m_Trigering = new HashSet<Collider>();
        private HashSet<Collider> m_TrigerIntersected = new HashSet<Collider>();

        public IReadOnlyCollection<Collider> TrigerIntersected => m_TrigerIntersected;

        // Unity
        private void Reset()
        {
            if (m_Collider == null)
            {
                m_Collider = GetComponent<Collider>();
            }
        }

        //private void OnTriggerEnter(Collider other)
        //{
        //    Debug.Log($"OnTriggerEnter:{name} with {other.name}", this);
        //}

        private void OnTriggerStay(Collider other)
        {
            m_Trigering.Add(other);
        }

        //private void OnTriggerExit(Collider other)
        //{
        //    Debug.Log($"OnTriggerExit:{name} with {other.name}", this);
        //}
    }
}