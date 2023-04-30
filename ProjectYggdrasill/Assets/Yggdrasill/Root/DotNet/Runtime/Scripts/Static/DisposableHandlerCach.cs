using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Yggdrasill
{
    public class DisposableHandlerCach
    {
        private static HashSet<CompositeDisposableHandler> m_Handlers = new HashSet<CompositeDisposableHandler>();

        public static IReadOnlyCollection<CompositeDisposableHandler> Handlers => m_Handlers;

        public static void Add(CompositeDisposableHandler handler)
        {
            m_Handlers.Add(handler);
        }

        public static void Remove(CompositeDisposableHandler handler)
        {
            if (m_Handlers.Contains(handler))
            {
                m_Handlers.Remove(handler);
            }
        }

        //[UnityEditor.MenuItem("Yggdrasill/Editor/DisposableHandlerCach/Clear")]
        public static void Clear()
        {
            m_Handlers.Clear();
        }

        //[UnityEditor.MenuItem("Yggdrasill/Editor/DisposableHandlerCach/Check")]
        public static void Check()
        {
            //UnityEngine.Debug.Log($"Handlers count : {m_Handlers.Count} / Not disposed : {m_Handlers.Where(x => !x.Disposed).Count()}");
        }
    }
}