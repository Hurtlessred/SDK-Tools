using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
{
    public abstract class BrakableMonoBehaviour : MonoBehaviour, IBrakable
    {
        string IBrakable.name => name;

        public abstract void OnBrake();
    }
}