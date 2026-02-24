using System;
using UnityEngine;
using UnityEngine.EventSystems;
using SDKTools.Draw;

namespace SDKTools.Message
{
    public class UniMessageAdapterGraph : UIBehaviour, IUniMessageReceiver
    {
        #region Inspector

        [SerializeField]
        private UniDrawGraph m_Graph = default;

        public UniDrawGraph Graph => m_Graph;

        #endregion Inspector

        private readonly DisposableHandler m_Handler = new DisposableHandler();

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (m_Graph == null)
            {
                m_Graph = GetComponent<UniDrawGraph>();
            }
        }

#endif

        protected override void OnDestroy()
        {
            m_Handler.DisposeAll();
        }

        public IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData value)
        {
            m_Handler.Reset();

            switch (value)
            {
                case float v:
                    m_Graph.AddValue(v);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<float>(name).Read(x => m_Graph.AddValue(x)));
                    break;

                case int v:
                    m_Graph.AddValue(v);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<int>(name).Read(x => m_Graph.AddValue(x)));
                    break;

                case bool v:
                    ImportBool(v);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<bool>(name).Read(x => ImportBool(x)));
                    break;

                case string v:
                    ImportString(v);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<string>(name).Read(x => ImportString(x)));
                    break;

                default:
                    ImportDefault(value);
                    m_Handler.Disposer.Add(MessageCache.GetEventReader<TData>(name).Read(x => ImportDefault(x)));
                    break;
            }

            return MessageCache.GetEventWriter<TData>(name);
        }

        private void ImportBool(bool value)
        {
            if (value)
            {
                m_Graph.AddValue(m_Graph.ValueRange);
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