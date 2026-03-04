using System;

namespace SDKTools.Develop
{
    public struct ConsoleInput<TData> : IEventReader<TData>
    {
        private IEventReader<TData> m_EventReader;

        public IUniConsoleItem Item { get; }

        public ConsoleInput(IUniConsoleItem item, IEventReader<TData> reader)
        {
            Item = item;
            m_EventReader = reader;
        }

        public IDisposable Read(Action<TData> action)
        {
            return m_EventReader.Read(action);
        }
    }

    public struct ConsoleOutput<TData> : IEventWriter<TData>
    {
        private IEventWriter<TData> m_EventWriter;

        public IUniConsoleItem Item { get; }

        public ConsoleOutput(IUniConsoleItem item, IEventWriter<TData> writer)
        {
            m_EventWriter = writer;
            Item = item;
        }

        public void Write(TData data)
        {
            m_EventWriter.Write(data);
        }
    }

    public struct ConsoleIO<TData> : IEventBus<TData>
    {
        private IEventReader<TData> m_EventReader;
        private IEventWriter<TData> m_EventWriter;

        public IUniConsoleItem Item { get; }

        public ConsoleIO(IUniConsoleItem item, IEventReader<TData> reader, IEventWriter<TData> writer)
        {
            Item = item;

            m_EventReader = reader;
            m_EventWriter = writer;
        }

        public IDisposable Read(Action<TData> action)
        {
            return m_EventReader.Read(action);
        }

        public void Write(TData data)
        {
            m_EventWriter.Write(data);
        }
    }
}