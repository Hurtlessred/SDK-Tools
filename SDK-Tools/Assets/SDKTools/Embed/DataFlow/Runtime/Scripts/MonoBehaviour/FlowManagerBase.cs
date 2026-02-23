using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.DataFlow
{
    /// <summary>
    /// Flowシステムの中央管理を行うmanagerクラス
    /// </summary>
    public abstract class FlowManagerBase<TValue> : MonoBehaviour, IFlowManager<TValue>
    {
        private class ValueCollector : IValueCollector<TValue>
        {
            // IValueCollector<TValue>
            void IValueCollector<TValue>.AddValue(TValue value)
            {
                m_List.Add(value);
            }

            // Member
            private List<TValue> m_List = new List<TValue>();

            /// <summary>
            /// 収集された値のリストを取得します
            /// </summary>
            public IReadOnlyList<TValue> List => m_List;

            /// <summary>
            /// 収集された値をクリアします
            /// </summary>
            public void Clear()
            {
                m_List.Clear();
            }
        }

        // ISimpleRegistry<IManageableFlowInput<TValue>>
        bool ISimpleRegistry<IManageableFlowInput<TValue>>.RequestRegister(IManageableFlowInput<TValue> input)
        {
            m_ComponentList.Add(input);
            m_InputList.Add(input);
            input.OnRegistered(this);
            return true;
        }

        bool ISimpleRegistry<IManageableFlowInput<TValue>>.RequestUnregister(IManageableFlowInput<TValue> input)
        {
            m_ComponentList.Remove(input);
            m_InputList.Remove(input);
            input.OnUnregistered(this);
            return true;
        }

        // ISimpleRegistry<IHapticOutput<TValue>>
        bool ISimpleRegistry<IFlowOutput<TValue>>.RequestRegister(IFlowOutput<TValue> output)
        {
            m_ComponentList.Add(output);
            m_OutputList.Add(output);
            output.OnRegistered(this);
            return true;
        }

        bool ISimpleRegistry<IFlowOutput<TValue>>.RequestUnregister(IFlowOutput<TValue> output)
        {
            m_ComponentList.Remove(output);
            m_OutputList.Remove(output);
            output.OnUnregistered(this);
            return true;
        }

        // ISimpleRegistry<IHapticDevice>
        bool ISimpleRegistry<IDataSource<TValue>>.RequestRegister(IDataSource<TValue> source)
        {
            m_ComponentList.Add(source);
            m_SourceList.Add(source);
            source.OnRegistered(this);
            return true;
        }

        bool ISimpleRegistry<IDataSource<TValue>>.RequestUnregister(IDataSource<TValue> source)
        {
            m_ComponentList.Remove(source);
            m_SourceList.Remove(source);
            source.OnUnregistered(this);
            return true;
        }

		// IHapticManager<TValue>
		IReadOnlyList<IFlowInput<TValue>> IFlowManager<TValue>.Inputs => m_InputList;
		IReadOnlyList<IFlowOutput<TValue>> IFlowManager<TValue>.Outputs => m_OutputList;
		IReadOnlyList<IDataSource<TValue>> IFlowManager<TValue>.Sources => m_SourceList;

        // Member
        private List<IFlowComponent> m_ComponentList = new List<IFlowComponent>();

        private List<IManageableFlowInput<TValue>> m_InputList = new List<IManageableFlowInput<TValue>>();
        private List<IFlowOutput<TValue>> m_OutputList = new List<IFlowOutput<TValue>>();
        private List<IDataSource<TValue>> m_SourceList = new List<IDataSource<TValue>>();
        private ValueCollector m_ValueCollector = new ValueCollector();

        // Unity
        private void OnEnable()
        {
            FlowManagerSetter<TValue>.TrySetInstance(this);
        }

        private void FixedUpdate()
        {
            NotifyBegin(m_ComponentList);

            CollectValues(m_InputList, m_ValueCollector);
            DistributeValues(m_OutputList, m_ValueCollector);

            NotifyEnd(m_ComponentList);
        }

        private void OnDisable()
        {
            FlowManagerSetter<TValue>.TryRemoveInstance(this);
        }

        private void NotifyBegin(IReadOnlyList<IFlowComponent> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == null) { continue; }

                list[i].BeginFrame();
            }
        }

        private void CollectValues(IReadOnlyList<IManageableFlowInput<TValue>> inputs, ValueCollector collector)
        {
            collector.Clear();

            foreach (var input in inputs)
            {
                if (input == null) { continue; }

                input.ApproveAllRegistrationRequests();

                for (int j = 0; j < input.Sources.Count; j++)
                {
                    if (input.Sources[j] == null) { continue; }

                    input.Sources[j].CollectValues(input, collector);
                }

                input.ApproveAllUnregistrationRequests();
            }
        }

        private void DistributeValues(IReadOnlyList<IFlowOutput<TValue>> outputs, ValueCollector collector)
        {
            foreach (var output in outputs)
            {
                if (output == null) { continue; }

                output.DistributeValues(collector.List);
            }
        }

        //private void CollectValues(IReadOnlyList<IManageableFlowInput<TValue>> inputs, ValueCollector collector)
        //{
        //    collector.Clear();

        //    for (int i = 0; i < inputs.Count; i++)
        //    {
        //        if (inputs[i] == null) { continue; }

        //        inputs[i].ApproveAllRegistrationRequests();

        //        for (int j = 0; j < inputs[i].Sources.Count; j++)
        //        {
        //            if (inputs[i].Sources[j] == null) { continue; }

        //            inputs[i].Sources[j].CollectValues(inputs[i], collector);
        //        }

        //        inputs[i].ApproveAllUnregistrationRequests();
        //    }
        //}

        //private void DistributeValues(IReadOnlyList<IFlowOutput<TValue>> outputs, ValueCollector collector)
        //{
        //    for (int i = 0; i < outputs.Count; i++)
        //    {
        //        if (outputs[i] == null) { continue; }

        //        outputs[i].DistributeValues(collector.List);
        //    }
        //}

        private void NotifyEnd(IReadOnlyList<IFlowComponent> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == null) { continue; }

                list[i].EndFrame();
            }
        }
    }
}