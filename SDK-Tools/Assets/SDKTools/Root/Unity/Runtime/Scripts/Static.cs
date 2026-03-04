using System;

namespace SDKTools
{
    public static class UniEventSystemSetter
    {
        public static bool TrySetInstance(IUniEventSystem system)
        {
            return StaticHolder<IUniEventSystem>.TrySetInstance(system);
        }

        public static bool TryRemoveInstance(IUniEventSystem system)
        {
            return StaticHolder<IUniEventSystem>.TryRemoveInstance(system);
        }

        public static void ResetInstance()
        {
            StaticHolder<IUniEventSystem>.ResetInstance();
        }
    }

    public static class UniEventSystemGetter
    {
        public interface IObserver : StaticHolder<IUniEventSystem>.IObserver
        { }

        public static bool HasInstance => StaticHolder<IUniEventSystem>.HasInstance;

        public static Action<IUniEventSystem> InstanceRegistered => StaticHolder<IUniEventSystem>.InstanceRegistered;
        public static Action<IUniEventSystem> InstanceUnregistered => StaticHolder<IUniEventSystem>.InstanceUnregistered;


        public static bool TryGetInstance(out IUniEventSystem system)
        {
            return StaticHolder<IUniEventSystem>.TryGetInstance(out system);
        }

        public static void Observe(IObserver observer)
        {
            StaticHolder<IUniEventSystem>.Observe(observer);
        }

        public static void Unobserve(IObserver observer)
        {
            StaticHolder<IUniEventSystem>.Unobserve(observer);
        }
    }
}