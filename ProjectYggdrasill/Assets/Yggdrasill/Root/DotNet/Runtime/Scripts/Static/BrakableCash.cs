using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
{
    public static class BrakableCash
    {
        private static HashSet<IBrakable> m_Brakables = new HashSet<IBrakable>();

        public static IReadOnlyCollection<IBrakable> Brakables => m_Brakables;

        public static void Add(IBrakable brakable)
        {
            m_Brakables.Add(brakable);
        }

        public static void Remove(IBrakable brakable)
        {
            if (m_Brakables.Contains(brakable))
            {
                m_Brakables.Remove(brakable);
            }
        }

        public static void Clear()
        {
            m_Brakables.Clear();
        }
    }
}
