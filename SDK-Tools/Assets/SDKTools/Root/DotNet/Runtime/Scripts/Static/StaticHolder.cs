using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools
{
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