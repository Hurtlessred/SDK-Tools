using System.Collections.Generic;

namespace Yggdrasill.Draw
{
    public interface IUniDrawGraph
    {
        int MaxCount { get; set; }
        bool ValuePerFrame { get; set; }
        bool KeepPreValue { get; set; }

        void AddValue(float value);

        void AddValue(IList<float> values);

        void ClearValues();
    }
}