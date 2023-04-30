using System;
using System.Collections.Generic;
using UniRx;

namespace Yggdrasill
{
    /*
    public class CompositeDisposableHandler : CompositeDisposableHandler<object>
    {
        private readonly string m_Name;
        private readonly Dictionary<Type, CompositeDisposable> m_DisposerDictionary = new Dictionary<Type, CompositeDisposable>();

        public CompositeDisposableHandler(string name = "")
        {
            m_Name = name;

#if UNITY_EDITOR
            DisposableHandlerCach.Add(this);
#endif
        }

        public ICollection<IDisposable> Reset<T>()
        {
            var type = typeof(T);

            if (m_DisposerDictionary.ContainsKey(type))
            {
                m_DisposerDictionary[type].Dispose();
                m_DisposerDictionary[type] = new CompositeDisposable();
            }
            else
            {
                m_DisposerDictionary.Add(type, new CompositeDisposable());
            }

            return m_DisposerDictionary[type];
        }

        public ICollection<IDisposable> GetDisposer<T>()
        {
            var type = typeof(T);

            if (m_DisposerDictionary.ContainsKey(type))
            {
                return m_DisposerDictionary[type];
            }
            else
            {
                throw new InvalidOperationException($"DisposableHandler dosen't reset");
            }
        }

        public void Dispose<T>()
        {
            var type = typeof(T);

            if (!string.IsNullOrEmpty(m_Name))
            {
                UnityEngine.Debug.Log($"DisposableHandler.Dispose<{type.Name}> : {m_Name}");
            }

            if (m_DisposerDictionary.ContainsKey(type))
            {
                m_DisposerDictionary[type].Dispose();
                m_DisposerDictionary.Remove(type);
            }
        }

        public bool Disposed { get; private set; } = false;

        public void DisposeAll()
        {
            if (!string.IsNullOrEmpty(m_Name))
            {
                UnityEngine.Debug.Log($"DisposableHandler.DisposeAll : {m_Name}");
            }

            foreach (var disposer in m_DisposerDictionary.Values)
            {
                disposer.Dispose();
            }

            m_DisposerDictionary.Clear();

            Disposed = true;
        }
    }
    */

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
