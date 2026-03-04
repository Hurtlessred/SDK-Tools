using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace SDKTools.CombinedCollider
{
    [RequireComponent(typeof(Rigidbody))]
    public class CombinedCollider : MonoBehaviour, ICombinedColliderManageable, IStatusCollector, CombinedColliderManagerGetter.IObserver
    {
        // ISimpleRegisterable<ICombinedColliderManager>
        void ISimpleRegisterable<ICombinedColliderManager>.OnRegistered(ICombinedColliderManager registry)
        {
            // Nothing
        }

        void ISimpleRegisterable<ICombinedColliderManager>.OnUnregistered(ICombinedColliderManager registry)
        {
            // Nothing
        }

        // ICombinedColliderManageable
        void ICombinedColliderManageable.UpdateRigidbodyStatus()
        {
            using (Utility.RentCopyedCollection(m_RigidbodyIntersected, out var intersected))
            {
                for (int i = 0; i < intersected.Length; i++)
                {
                    if (intersected[i] == null)
                    {
                        m_RigidbodyIntersected.Remove(intersected[i]);
                        continue;
                    }

                    if (!m_RigidbodyColliding.Contains(intersected[i]))
                    {
                        m_RigidbodyIntersected.Remove(intersected[i]);

                        if (intersected[i].TryGetComponent<CombinedCollider>(out var cc))
                        {
                            m_OnCollisionExit.Invoke(cc);
                        }
                    }
                }
            }

            using (Utility.RentCopyedCollection(m_RigidbodyColliding, out var colliding))
            {
                for (int i = 0; i < colliding.Length; i++)
                {
                    if (colliding[i] == null)
                    {
                        m_RigidbodyColliding.Remove(colliding[i]);
                        continue;
                    }

                    if (!m_RigidbodyIntersected.Contains(colliding[i]))
                    {
                        m_RigidbodyIntersected.Add(colliding[i]);

                        if (colliding[i].TryGetComponent<CombinedCollider>(out var cc))
                        {
                            m_OnCollisionEnter.Invoke(cc);
                        }
                    }
                }
            }

            m_RigidbodyColliding.Clear();
        }

        void ICombinedColliderManageable.UpdateAllColliderStatus()
        {
            foreach (IColliderStatusManageable status in m_ChildrenColliderStatus)
            {
                status.UpdateColliderStatus(this);
            }
        }

        void ICombinedColliderManageable.UpdateAllTrigerIntersection()
        {
            foreach (var changed in m_TrigerStatusChanged)
            {
                if (m_TrigerIntersected.Contains(changed.Parent) && !Intersect(changed.Parent))
                {
                    m_TrigerIntersected.Remove(changed.Parent);
                    m_OnTrigerExit.Invoke(changed);
                }
                else if (!m_TrigerIntersected.Contains(changed.Parent) && Intersect(changed.Parent))
                {
                    m_TrigerIntersected.Add(changed.Parent);
                    m_OnTrigerEnter.Invoke(changed);
                }
            }

            m_TrigerStatusChanged.Clear();
        }

        // IStatusCollector
        bool IStatusCollector.TrySetTrigerStatusChanged(ColliderStatus status)
        {
            return m_TrigerStatusChanged.Add(status);
        }

        // CombinedColliderManagerGetter.IObserver
        void StaticHolder<ICombinedColliderManager>.IObserver.InstanceRegistered(ICombinedColliderManager instance)
        {
            instance.RequestRegister(this);
        }

        void StaticHolder<ICombinedColliderManager>.IObserver.InstanceUnregistered(ICombinedColliderManager instance)
        {
            instance.RequestUnregister(this);
        }

        // Member

        #region Inspector

        [SerializeField]
        private Rigidbody m_Rigidbody;

        public Rigidbody Rigidbody => m_Rigidbody;

        [SerializeField]
        private List<ColliderStatus> m_ChildrenColliderStatus = new List<ColliderStatus>();

        public IReadOnlyList<ColliderStatus> Children => m_ChildrenColliderStatus;

        [SerializeField]
        private UnityEvent<CombinedCollider> m_OnCollisionEnter = new UnityEvent<CombinedCollider>();

        public UnityEvent<CombinedCollider> OnCollisionEnter => m_OnCollisionEnter;

        [SerializeField]
        private UnityEvent<CombinedCollider> m_OnCollisionExit = new UnityEvent<CombinedCollider>();

        public UnityEvent<CombinedCollider> OnCollisionExit => m_OnCollisionExit;

        [SerializeField]
        private UnityEvent<ColliderStatus> m_OnTrigerEnter = new UnityEvent<ColliderStatus>();

        public UnityEvent<ColliderStatus> OnTrigerEnter => m_OnTrigerEnter;

        [SerializeField]
        private UnityEvent<ColliderStatus> m_OnTrigerExit = new UnityEvent<ColliderStatus>();

        public UnityEvent<ColliderStatus> OnTrigerExit => m_OnTrigerExit;

        #endregion Inspector

        private HashSet<Rigidbody> m_RigidbodyColliding = new HashSet<Rigidbody>();
        private HashSet<Rigidbody> m_RigidbodyIntersected = new HashSet<Rigidbody>();

        private HashSet<ColliderStatus> m_TrigerStatusChanged = new HashSet<ColliderStatus>();
        private HashSet<CombinedCollider> m_TrigerIntersected = new HashSet<CombinedCollider>();

        [ContextMenu("Break")]
        private void Break()
        { }

        [ContextMenu("Setup Children")]
        private void SetupChildren()
        {
            m_ChildrenColliderStatus.Clear();

            var statuses = GetComponentsInChildren<ColliderStatus>();

            m_ChildrenColliderStatus.AddRange(statuses);

            foreach (IColliderStatusManageable status in statuses)
            {
                status.TrySetParent(this);
            }
        }

        private bool Intersect(CombinedCollider cc)
        {
            foreach (var self in m_ChildrenColliderStatus)
            {
                foreach (var other in cc.Children)
                {
                    if (self.TrigerIntersected.Contains(other.Collider))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Unity
        private void Reset()
        {
            if (m_Rigidbody == null)
            {
                m_Rigidbody = GetComponent<Rigidbody>();
            }

            SetupChildren();
        }

        private void OnEnable()
        {
            CombinedColliderManagerGetter.Observe(this);
        }

        private void OnDisable()
        {
            CombinedColliderManagerGetter.Unobserve(this);
        }

        //private void OnCollisionEnter(Collision collision)
        //{
        //    Debug.Log($"OnCollisionEnter:{name}", this);
        //}

        private void OnCollisionStay(Collision collision)
        {
            m_RigidbodyColliding.Add(collision.rigidbody);
        }

        //private void OnCollisionExit(Collision collision)
        //{
        //    Debug.Log($"OnCollisionExit:{name}", this);
        //}
    }
}