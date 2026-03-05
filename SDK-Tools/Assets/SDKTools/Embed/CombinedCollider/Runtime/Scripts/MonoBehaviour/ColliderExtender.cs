using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SDKTools.CombinedCollider
{
    [RequireComponent(typeof(Collider))]
    public class ColliderExtender : MonoBehaviour
    {
        [ContextMenu("Break")]
        private void Break()
        { }

        #region Inspector

        [SerializeField]
        private Collider m_Collider;

        public Collider Collider => m_Collider;

        [SerializeField]
        private UnityEvent<Collider> m_OnTrigerEnter = new UnityEvent<Collider>();

        public UnityEvent<Collider> OnTrigerEnter => m_OnTrigerEnter;

        [SerializeField]
        private UnityEvent<Collider> m_OnTrigerStay = new UnityEvent<Collider>();

        public UnityEvent<Collider> OnTrigerStay => m_OnTrigerStay;

        [SerializeField]
        private UnityEvent<Collider> m_OnTrigerExit = new UnityEvent<Collider>();

        public UnityEvent<Collider> OnTrigerExit => m_OnTrigerExit;

        #endregion Inspector

        private HashSet<Collider> m_Trigering = new HashSet<Collider>();
        private HashSet<Collider> m_TrigerIntersected = new HashSet<Collider>();

        public IReadOnlyCollection<Collider> TrigerIntersected => m_TrigerIntersected;

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (m_Collider == null)
            {
                m_Collider = GetComponent<Collider>();
            }
        }
#endif

        private void OnTriggerStay(Collider other)
        {
            m_Trigering.Add(other);
        }

        private void FixedUpdate()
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

                        m_OnTrigerExit.Invoke(intersected[i]);
                        continue;
                    }

                    m_OnTrigerStay.Invoke(intersected[i]);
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

                        m_OnTrigerEnter.Invoke(trigering[i]);
                    }
                }
            }

            m_Trigering.Clear();
        }
    }
}