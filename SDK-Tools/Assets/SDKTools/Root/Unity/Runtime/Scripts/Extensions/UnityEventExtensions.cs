using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SDKTools
{
    public static class UnityEventExtensions
    {
        public static IDisposable Read(this Slider.SliderEvent e, UnityAction<float> action)
        {
            e.AddListener(action);

            return ValueDisposable.Create(e, action, (e, action) => e.RemoveListener(action));
        }
    }
}