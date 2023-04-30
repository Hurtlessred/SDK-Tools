using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Yggdrasill
{
    public class ListPool<Item>
    {
        private ConcurrentBag<List<Item>> m_Bag = new ConcurrentBag<List<Item>>();

        public List<Item> Rent()
        {
            if (m_Bag.TryTake(out List<Item> list))
            {
                return list;
            }
            else
            {
                //Debug.LogWarning("new List generated in ListPool");

                return new List<Item>();
            }
        }

        public void Return(List<Item> list, bool clear = true)
        {
            if (clear)
            {
                list.Clear();
            }

            m_Bag.Add(list);
        }
    }
}