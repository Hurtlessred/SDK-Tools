using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace SDKTools.Message
{
    public static class MessageCache
    {
        public static IEventReader<TData> GetEventReader<TData>(string name)
        {
            return MessageCacheOf<TData>.Get(name);
        }

        public static IEventWriter<TData> GetEventWriter<TData>(string name)
        {
            return MessageCacheOf<TData>.Get(name);
        }

        public static void SendMessage<TData>(string name, TData data)
        {
            MessageCacheOf<TData>.Write(name, data);
        }

        private static class MessageCacheOf<TData>
        {
            private static ConcurrentDictionary<string, IEventBus<TData>> s_Dictionary = new ConcurrentDictionary<string, IEventBus<TData>>();

            private static readonly EventBus<KeyValuePair<string, IEventBus<TData>>> m_MessageAdded = new EventBus<KeyValuePair<string, IEventBus<TData>>>();

            public static IEventReader<KeyValuePair<string, IEventBus<TData>>> OnMessageAdded()
            {
                return m_MessageAdded;
            }

            private static readonly EventBus<KeyValuePair<string, IEventBus<TData>>> m_MessageRemoved = new EventBus<KeyValuePair<string, IEventBus<TData>>>();

            public static IEventReader<KeyValuePair<string, IEventBus<TData>>> OnMessageRemoved()
            {
                return m_MessageRemoved;
            }

            public static IEventBus<TData> Get(string name)
            {
                return s_Dictionary.GetOrAdd(name, GenerateBus(name));
            }

            public static void Write(string name, TData data)
            {
                Get(name).Write(data);
            }

            public static bool Remove(string name)
            {
                var result = s_Dictionary.TryRemove(name, out IEventBus<TData> subject);

                if (result)
                {
                    m_MessageRemoved.Write(new KeyValuePair<string, IEventBus<TData>>(name, subject));
                }

                return result;
            }

            public static IReadOnlyCollection<string> GetExsistingMessages()
            {
                return s_Dictionary.Keys.ToArray();
            }

            private static IEventBus<TData> GenerateBus(string name)
            {
                var bus = new EventBus<TData>();

                m_MessageAdded.Write(new KeyValuePair<string, IEventBus<TData>>(name, bus));

                return bus;
            }
        }
    }
}