using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill
{
    public class ReactivePanel : Graphic
    {

#if UNITY_EDITOR

        protected override void Reset()
        {
            color = Color.clear;
        }

#endif

    }
}