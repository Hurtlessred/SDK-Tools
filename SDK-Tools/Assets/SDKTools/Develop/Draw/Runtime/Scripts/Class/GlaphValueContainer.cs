using System.Collections.Generic;

namespace SDKTools.Draw
{
    public class GlaphValueContainer
    {
        private LimitedList<float> m_Values = default;

        public IReadOnlyList<float> Values => m_Values;

        public int MaxValueCount
        {
            get { return m_Values.MaxItemCount; }
            set { m_Values.MaxItemCount = value; }
        }

        public bool ValuePerFrame { get; set; } = true;
        public bool KeepPreValue { get; set; } = true;

        private bool m_ValueAdded = false;

        public GlaphValueContainer(int maxCount = 90)
        {
            m_Values = new LimitedList<float>(maxCount);
        }

        public void Add(float value)
        {
            if (ValuePerFrame)
            {
                if (m_ValueAdded)
                {
                    m_Values[m_Values.Count - 1] = value;
                }
                else
                {
                    m_Values.Add(value);
                    m_ValueAdded = true;
                }
            }
            else
            {
                m_Values.Add(value);
            }
        }

        public void Add(IReadOnlyList<float> values)
        {
            if (ValuePerFrame)
            {
                if (m_ValueAdded)
                {
                    m_Values[m_Values.Count - 1] = values[values.Count - 1];
                }
                else
                {
                    m_Values.Add(values[values.Count - 1]);
                    m_ValueAdded = true;
                }
            }
            else
            {
                m_Values.AddRange(values);
            }
        }

        public void Clear()
        {
            m_Values.Clear();
        }

        public void EndOneFrame()
        {
            if (ValuePerFrame && !m_ValueAdded)
            {
                if (m_Values.Count == 0)
                {
                    Add(0);
                }
                else if (KeepPreValue)
                {
                    Add(m_Values[m_Values.Count - 1]);
                }
                else
                {
                    Add(0);
                }
            }

            m_ValueAdded = false;
        }
    }
}