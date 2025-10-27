using System;
using System.Collections.Generic;


namespace SDKTools
{
    public class CompositeDisposableHandler : CompositeDisposableHandler<object>
    {
        public CompositeDisposableHandler(string name = "") : base(name)
        {
        }
    }

    public class CompositeDisposableHandler<TKey>
    {
        private readonly string m_Name;
        private readonly Dictionary<TKey, CompositeDisposable> m_DisposerDictionary = new Dictionary<TKey, CompositeDisposable>();

        public CompositeDisposableHandler(string name = "")
        {
            m_Name = name;
        }

        public ICollection<IDisposable> Reset(TKey key)
        {
            if (!string.IsNullOrEmpty(m_Name))
            {
                UnityEngine.Debug.Log($"CompositeDisposableHandler.Reset<{key}> : {m_Name}");
            }

            if (m_DisposerDictionary.ContainsKey(key))
            {
                m_DisposerDictionary[key].Dispose();
                m_DisposerDictionary[key] = new CompositeDisposable();
            }
            else
            {
                m_DisposerDictionary.Add(key, new CompositeDisposable());
            }

            return m_DisposerDictionary[key];
        }

        public ICollection<IDisposable> GetDisposer(TKey key)
        {
            if (!string.IsNullOrEmpty(m_Name))
            {
                UnityEngine.Debug.Log($"CompositeDisposableHandler.GetDisposer<{key}> : {m_Name}");

            }
            if (m_DisposerDictionary.ContainsKey(key))
            {
                return m_DisposerDictionary[key];
            }
            else
            {
                throw new InvalidOperationException($"CompositeDisposableHandler dosen't reset");
            }
        }

        public void Dispose(TKey key)
        {
            if (!string.IsNullOrEmpty(m_Name))
            {
                UnityEngine.Debug.Log($"CompositeDisposableHandler.Dispose<{key}> : {m_Name}");
            }

            if (m_DisposerDictionary.ContainsKey(key))
            {
                m_DisposerDictionary[key].Dispose();
                m_DisposerDictionary.Remove(key);
            }
        }

        public bool Disposed { get; private set; } = false;

        public void DisposeAll()
        {
            if (!string.IsNullOrEmpty(m_Name))
            {
                UnityEngine.Debug.Log($"CompositeDisposableHandler.DisposeAll : {m_Name}");
            }

            foreach (var disposer in m_DisposerDictionary.Values)
            {
                disposer.Dispose();
            }

            m_DisposerDictionary.Clear();

            Disposed = true;
        }
    }
}
