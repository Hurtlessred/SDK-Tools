using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Draw
{
    public interface IUniDrawGraph
    {
        int MaxCount { get; set; }
        bool ValuePerFrame { get; set; }
        bool KeepPreValue { get; set; }

        void AddValue(float value);

        void AddValue(IReadOnlyList<float> values);

        void ClearValues();
    }
}
