using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Develop
{
    public static class UniConsole
    {
        public interface IObserver : StaticHolder<IUniConsole>.IObserver { }

        public static bool HasInstance => StaticHolder<IUniConsole>.HasInstance;

        public static Action<IUniConsole> InstanceRegistered => StaticHolder<IUniConsole>.InstanceRegistered;
        public static Action<IUniConsole> InstanceUnregistered = StaticHolder<IUniConsole>.InstanceUnregistered;

        public static bool TrySetInstance(IUniConsole console)
        {
            return StaticHolder<IUniConsole>.TrySetInstance(console);
        }

        public static bool TryRemoveInstance(IUniConsole console)
        {
            return StaticHolder<IUniConsole>.TryRemoveInstance(console);
        }

        public static void ResetInstance()
        {
            StaticHolder<IUniConsole>.ResetInstance();
        }

        public static bool TryGetInstance(out IUniConsole console)
        {
            return StaticHolder<IUniConsole>.TryGetInstance(out console);
        }

        public static void Observe(IObserver observer)
        {
            StaticHolder<IUniConsole>.Observe(observer);
        }

        public static void Unobserve(IObserver observer)
        {
            StaticHolder<IUniConsole>.Unobserve(observer);
        }
    }
}
