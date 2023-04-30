using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UniRx;

namespace Yggdrasill.Message
{
    public static class MessageCache
    {
        public static IObservable<TData> GetObservable<TData>(string name)
        {
            return MessageCacheOf<TData>.GetSubject(name);
        }

        public static IObserver<TData> GetObserver<TData>(string name)
        {
            return MessageCacheOf<TData>.GetSubject(name);
        }

        public static void SendMessage<TData>(string name, TData value)
        {
            var subject = MessageCacheOf<TData>.GetSubject(name);

            subject.OnNext(value);
        }

        private static class MessageCacheOf<TData>
        {
            private static ConcurrentDictionary<string, ISubject<TData>> s_Dictionary = new ConcurrentDictionary<string, ISubject<TData>>();

            private static readonly Subject<KeyValuePair<string, ISubject<TData>>> m_MessageAdded = new Subject<KeyValuePair<string, ISubject<TData>>>();

            public static IObservable<KeyValuePair<string, ISubject<TData>>> OnMessageAdded()
            {
                return m_MessageAdded;
            }

            private static readonly Subject<KeyValuePair<string, ISubject<TData>>> m_MessageRemoved = new Subject<KeyValuePair<string, ISubject<TData>>>();

            public static IObservable<KeyValuePair<string, ISubject<TData>>> OnMessageRemoved()
            {
                return m_MessageRemoved;
            }

            public static ISubject<TData> GetSubject(string name)
            {
                return s_Dictionary.GetOrAdd(name, GenerateSubject(name));
            }

            public static bool RemoveSubject(string name)
            {
                var result = s_Dictionary.TryRemove(name, out ISubject<TData> subject);

                if (result)
                {
                    m_MessageRemoved.OnNext(new KeyValuePair<string, ISubject<TData>>(name, subject));
                }

                return result;
            }

            public static IReadOnlyCollection<string> GetExsistingMessages()
            {
                return s_Dictionary.Keys.ToArray();
            }

            private static ISubject<TData> GenerateSubject(string name)
            {
                var subject = new Subject<TData>();

                m_MessageAdded.OnNext(new KeyValuePair<string, ISubject<TData>>(name, subject));

                return subject;
            }
        }
    }
}