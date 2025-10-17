using System;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SDKTools.Draw;

namespace SDKTools.Message
{
    public class UniMessageAdapterUIGraph : UIBehaviour, IUniMessageReceiver
    {
        #region Inspector

        [SerializeField]
        private UniDrawUIGraph m_Graph = default;

        public UniDrawUIGraph Graph => m_Graph;

        [SerializeField]
        private Image m_BackGround = default;

        public Image BackGround => m_BackGround;

        #endregion Inspector

        private string m_MessageName = default;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (m_Graph == null)
            {
                m_Graph = GetComponent<UniDrawUIGraph>();
            }
        }

#endif

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        public IObserver<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            m_MessageName = name;

            m_Handler.Reset();

            switch (value)
            {
                case float v:
                    m_Graph.AddValue(v);
                    MessageCache.GetObservable<float>(m_MessageName).Subscribe(x => m_Graph.AddValue(x)).AddTo(m_Handler.Disposer);
                    break;

                case int v:
                    m_Graph.AddValue(v);
                    MessageCache.GetObservable<int>(m_MessageName).Subscribe(x => m_Graph.AddValue(x)).AddTo(m_Handler.Disposer);
                    break;

                case bool v:
                    ImportBool(v);
                    MessageCache.GetObservable<bool>(m_MessageName).Subscribe(x => ImportBool(x)).AddTo(m_Handler.Disposer);
                    break;

                case string v:
                    ImportString(v);
                    MessageCache.GetObservable<string>(m_MessageName).Subscribe(x => ImportString(x)).AddTo(m_Handler.Disposer);
                    break;

                default:
                    ImportDefault(value);
                    MessageCache.GetObservable<TData>(m_MessageName).Subscribe(x => ImportDefault(x)).AddTo(m_Handler.Disposer);
                    break;
            }

            return MessageCache.GetObserver<TData>(m_MessageName);
        }

        private void ImportBool(bool value)
        {
            if (value)
            {
                m_Graph.AddValue(m_Graph.MaxValue);
            }
            else
            {
                m_Graph.AddValue(0);
            }
        }

        private void ImportString(string value)
        {
            if (float.TryParse(value, out float f))
            {
                m_Graph.AddValue(f);
            }
            else
            {
                m_Handler.DisposeAll();
                Debug.LogWarning($"Parse was failed! {value}");
            }
        }

        private void ImportDefault<TData>(TData value)
        {
            switch (value)
            {
                case float f:
                    m_Graph.AddValue(f);
                    break;

                default:
                    m_Handler.DisposeAll();
                    Debug.LogWarning($"Cast was failed! {typeof(TData).Name} to {nameof(Single)}");
                    break;
            }
        }
    }
}