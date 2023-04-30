using System;
using System.Collections.Generic;

namespace Yggdrasill
{
    /// <summary>
    /// Provide list has limited length
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [Serializable]
    public class LimitedList<T> : List<T>
    {
        private int m_MaxItemCount;

        /// <summary>
        /// Max item count
        /// </summary>
        public int MaxItemCount
        {
            get { return m_MaxItemCount; }

            set
            {
                m_MaxItemCount = value;

                if (Count > m_MaxItemCount)
                {
                    RemoveRange(0, Count - MaxItemCount);
                }
            }
        }

        /// <summary>
        /// constructor
        /// </summary>
        public LimitedList() : base() { }

        /// <summary>
        /// constructor
        /// </summary>
        public LimitedList(int maxItemCount) : base(maxItemCount)
        {
            m_MaxItemCount = maxItemCount;
        }

        /// <summary>
        /// Add item
        /// </summary>
        /// <param name="item"></param>
        public new void Add(T item)
        {
            base.Add(item);

            if (MaxItemCount != 0 && Count > MaxItemCount)
            {
                RemoveAt(0);
            }
        }

        /// <summary>
        /// Add maltiple item
        /// </summary>
        /// <param name="collection"></param>
        public new void AddRange(IEnumerable<T> collection)
        {
            base.AddRange(collection);

            if (MaxItemCount != 0 && Count > MaxItemCount)
            {
                RemoveRange(0, Count - MaxItemCount);
            }
        }

        /// <summary>
        /// Insert item
        /// </summary>
        /// <param name="index"></param>
        /// <param name="item"></param>
        public new void Insert(int index, T item)
        {
            base.Insert(index, item);

            if (MaxItemCount != 0 && Count > MaxItemCount)
            {
                RemoveAt(0);
            }
        }

        /// <summary>
        /// Insert maltiple item
        /// </summary>
        /// <param name="index"></param>
        /// <param name="collection"></param>
        public new void InsertRange(int index, IEnumerable<T> collection)
        {
            base.InsertRange(index, collection);

            if (MaxItemCount != 0 && Count > MaxItemCount)
            {
                RemoveRange(0, Count - MaxItemCount);
            }
        }
    }
}