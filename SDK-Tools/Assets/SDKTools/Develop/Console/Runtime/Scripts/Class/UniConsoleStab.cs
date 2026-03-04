using System;
using UnityEngine;

namespace SDKTools.Develop
{
    public sealed class UniConsoleStab : IUniConsole
    {
        #region Static

        private static class EventBusHolder<TData>
        {
            public static EventBusStub<TData> Bus { get; } = new EventBusStub<TData>();
        }

        public static void Generate()
        {
            UniConsole.TrySetInstance(new UniConsoleStab());
        }

        #endregion Static

        private UniConsoleItmeStub m_UniConsoleItemStab = new UniConsoleItmeStub();

        IEventReader<TData> IUniConsole.GetEventReader<TData>(string name)
        {
            return EventBusHolder<TData>.Bus;
        }

        IEventWriter<TData> IUniConsole.GetEventWriter<TData>(string name)
        {
            return EventBusHolder<TData>.Bus;
        }

        ConsoleInput<TData> IUniConsole.GetInput<TData>(string name, TData value)
        {
            return new ConsoleInput<TData>(m_UniConsoleItemStab, EventBusHolder<TData>.Bus);
        }

        ConsoleInput<TData> IUniConsole.GetInput<TData>(string name, TData value, ICustom custom)
        {
            return new ConsoleInput<TData>(m_UniConsoleItemStab, EventBusHolder<TData>.Bus);
        }

        ConsoleOutput<TData> IUniConsole.GetOutput<TData>(string name, TData value)
        {
            return new ConsoleOutput<TData>(m_UniConsoleItemStab, EventBusHolder<TData>.Bus);
        }

        ConsoleOutput<TData> IUniConsole.GetOutput<TData>(string name, TData value, ICustom custom)
        {
            return new ConsoleOutput<TData>(m_UniConsoleItemStab, EventBusHolder<TData>.Bus);
        }

        ConsoleIO<TData> IUniConsole.GetIO<TData>(string name, TData value)
        {
            return new ConsoleIO<TData>(m_UniConsoleItemStab, EventBusHolder<TData>.Bus, EventBusHolder<TData>.Bus);
        }

        ConsoleIO<TData> IUniConsole.GetIO<TData>(string name, TData value, ICustom custom)
        {
            return new ConsoleIO<TData>(m_UniConsoleItemStab, EventBusHolder<TData>.Bus, EventBusHolder<TData>.Bus);
        }

        void IUniConsole.SendMessage<TData>(string name, TData value)
        {
        }

        public bool RequestRegister(string name, IUniConsoleItem registerable)
        {
            return true;
        }

        public bool RequestUnregister(string name, IUniConsoleItem registerable)
        {
            return true;
        }
    }

    public class DisposableStub : IDisposable
    {
        public void Dispose()
        { }
    }

    public class EventBusStub<TData> : IEventBus<TData>
    {
        private static DisposableStub s_DisposableStab = new DisposableStub();

        public IDisposable Read(Action<TData> action)
        {
            return s_DisposableStab;
        }

        public void Write(TData data)
        {
        }
    }

    public class UniConsoleItmeStub : IUniConsoleItem
    {
        public Color Color { get; set; } = Color.white;

        private static class EventBusHolder<T>
        {
            public static EventBusStub<T> Bus { get; } = new EventBusStub<T>();
        }

        public IEventWriter<TData> Initialize<TData>(string name)
        {
            return EventBusHolder<TData>.Bus;
        }

        public IEventWriter<TData> Initialize<TData>(string name, UniConsoleCustoms.IUIGraph custom)
        {
            return EventBusHolder<TData>.Bus;
        }

        public void OnRegistered(string name, IUniConsole registry)
        {
        }

        public void OnUnregistered(string name, IUniConsole registry)
        {
        }

        public void Dispose()
        {
        }
    }
}