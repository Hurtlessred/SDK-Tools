using System;
using System.Buffers;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools
{
    public static class ValueDisposable
    {
        public static Disposable Default() => new();

        public static Disposable Create(Action onDispose) => new(onDispose);

        public readonly struct Disposable : IDisposable
        {
            private readonly Action onDispose;

            internal Disposable(Action onDispose)
            {
                this.onDispose = onDispose;
            }

            void IDisposable.Dispose()
            {
                onDispose?.Invoke();
            }
        }

        public static Disposable<T> Create<T>(T state, Action<T> onDispose) => new(state, onDispose);

        public readonly struct Disposable<T> : IDisposable
        {
            private readonly T state;
            private readonly Action<T> onDispose;

            internal Disposable(T state, Action<T> onDispose)
            {
                this.state = state;
                this.onDispose = onDispose;
            }

            void IDisposable.Dispose()
            {
                onDispose?.Invoke(state);
            }
        }

        public static Disposable<T0, T1> Create<T0, T1>(T0 state0, T1 state1, Action<T0, T1> onDispose) => new(state0, state1, onDispose);

        public readonly struct Disposable<T0, T1> : IDisposable
        {
            private readonly T0 state0;
            private readonly T1 state1;
            private readonly Action<T0, T1> onDispose;

            internal Disposable(T0 state0, T1 state1, Action<T0, T1> onDispose)
            {
                this.state0 = state0;
                this.state1 = state1;
                this.onDispose = onDispose;
            }

            void IDisposable.Dispose()
            {
                onDispose?.Invoke(state0, state1);
            }
        }
    }

    public static class Utility
    {
        public static ValueDisposable.Disposable<T[]> RentCopyedCollection<T>(ICollection<T> collection, out ReadOnlySpan<T> span)
        {
            var array = ArrayPool<T>.Shared.Rent(collection.Count);
            collection.CopyTo(array, 0);

            span = new ReadOnlySpan<T>(array, 0, collection.Count);

            return ValueDisposable.Create(array, array => ArrayPool<T>.Shared.Return(array));
        }
    }

    public static class StaticHolder<TInstance> where TInstance : class
    {
        public interface IObserver
        {
            public void InstanceRegistered(TInstance instance);

            public void InstanceUnregistered(TInstance instance);
        }

        private static TInstance m_Instance;
        public static bool HasInstance => m_Instance != null;

        private static event Action<TInstance> m_InstanceRegistered;

        public static Action<TInstance> InstanceRegistered => m_InstanceRegistered;

        private static event Action<TInstance> m_InstanceUnregistered;

        public static Action<TInstance> InstanceUnregistered = m_InstanceUnregistered;

        public static bool TrySetInstance(TInstance instance)
        {
            if (m_Instance == null)
            {
                m_Instance = instance;
                m_InstanceRegistered?.Invoke(instance);
                return true;
            }
            else
            {
                Debug.LogError($"Instance already exist");
                return false;
            }
        }

        public static bool TryRemoveInstance(TInstance instance)
        {
            if (m_Instance == instance)
            {
                m_Instance = null;
                m_InstanceUnregistered?.Invoke(instance);
                return true;
            }
            else
            {
                Debug.LogError($"Instance not matched");
                return false;
            }
        }

        public static void ResetInstance()
        {
            if (m_Instance != null)
            {
                m_InstanceUnregistered?.Invoke(m_Instance);
            }

            m_Instance = null;
        }

        public static bool TryGetInstance(out TInstance instance)
        {
            instance = m_Instance;
            return instance != null;
        }

        public static void Observe(IObserver observer)
        {
            if (m_Instance != null)
            {
                observer.InstanceRegistered(m_Instance);
            }

            m_InstanceRegistered += observer.InstanceRegistered;
            m_InstanceUnregistered += observer.InstanceUnregistered;
        }

        public static void Unobserve(IObserver observer)
        {
            if (m_Instance != null)
            {
                observer.InstanceUnregistered(m_Instance);
            }

            m_InstanceRegistered -= observer.InstanceRegistered;
            m_InstanceUnregistered -= observer.InstanceUnregistered;
        }
    }
}