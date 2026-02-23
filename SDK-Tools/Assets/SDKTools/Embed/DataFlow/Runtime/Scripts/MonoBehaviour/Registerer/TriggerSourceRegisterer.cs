using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// trigger（Collider接触）によってDataSourceを自動登録・解除するregistererクラス
    /// </summary>
    public class TriggerSourceRegisterer<TValue> : MonoBehaviour, IRegisterer
    {
        // IRegisterer
        Type IRegisterer.RegistererType => typeof(TriggerRegisterer<TValue>);

        // Member
        [SerializeField]
        private List<DataSourceBase<TValue>> m_DataSourceList;

        private HashSet<IFlowInput<TValue>> m_TriggeringInput = new HashSet<IFlowInput<TValue>>();
        private HashSet<IFlowInput<TValue>> m_IntersectedInput = new HashSet<IFlowInput<TValue>>();

        // Unity
        private void OnTriggerStay(Collider other)
        {
            UpdateTriggerState(other);
        }
        
        private void FixedUpdate()
        {
            UpdateIntersection();
        }

        private void OnDisable()
        {
            ResetIntersection();
        }

        // Method
        private void UpdateTriggerState(Collider other)
        {
            UpdateTriggerState(other, m_TriggeringInput);
        }

        private void UpdateIntersection()
        {
            UpdateIntersection(m_DataSourceList, m_IntersectedInput, m_TriggeringInput);
        }

        private void ResetIntersection()
        {
            m_TriggeringInput.Clear();

            UpdateIntersection();
        }

        private void UpdateTriggerState(Collider collider, HashSet<IFlowInput<TValue>> set)
        {
            if (TriggerRegisterer<TValue>.TryGetInput(collider, out var input))
            {
                set.Add(input);
            }
            //else
            //{
            //    Debug.LogWarning($"[{name}] failed to find input from collider", this);
            //}
        }

        private void UpdateIntersection(List<DataSourceBase<TValue>> list, HashSet<IFlowInput<TValue>> intersected, HashSet<IFlowInput<TValue>> triggering)
        {
            using (Utility.RentCopyedCollection(intersected, out var copyIntersected))
            {
                for (int i = 0; i < copyIntersected.Length; i++)
                {
                    if (copyIntersected[i] == null)
                    {
                        intersected.Remove(copyIntersected[i]);

                        Debug.LogWarning($"[{name}] object maybe destroyed", this);
                        continue;
                    }

                    if (!triggering.Contains(copyIntersected[i]))
                    {
                        for (int j = 0; j < list.Count; j++)
                        {
                            if (!copyIntersected[i].RequestUnregister(this, list[j]))
                            {
                                Debug.LogWarning($"[{name}] RequestUnregister rejected", this);
                            }
                        }

                        intersected.Remove(copyIntersected[i]);
                    }
                    else
                    {
                        // Stay;
                    }
                }
            }

            using (Utility.RentCopyedCollection(triggering, out var copyTrigering))
            {
                for (int i = 0; i < copyTrigering.Length; i++)
                {
                    if (copyTrigering[i] == null)
                    {
                        triggering.Remove(copyTrigering[i]);

                        Debug.LogWarning($"[{name}] object maybe destroyed", this);
                        continue;
                    }

                    if (!intersected.Contains(copyTrigering[i]))
                    {
                        intersected.Add(copyTrigering[i]);

                        for (int j = 0; j < list.Count; j++)
                        {
                            if (!copyTrigering[i].RequestRegister(this, list[j]))
                            {
                                Debug.LogWarning($"[{name}] RequestRegister rejected", this);
                            }
                        }
                    }
                }
            }

            triggering.Clear();
        }
    }
}
