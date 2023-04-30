using System;
using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
{
    public abstract class AccessibleMonoBehaviour : BrakableMonoBehaviour
    {
        protected void SetInstance<T>(T instance)
        {
            AccessibleObjectHolder<T>.SetInstance(instance);
        }

        protected void RemoveInstance<T>(T instance)
        {
            AccessibleObjectHolder<T>.RemoveInstance(instance);
        }

        protected void SetError<T>()
        {
            AccessibleObjectHolder<T>.SetError();
        }
    }

    public abstract class AccessibleMonoBehaviour<T> : BrakableMonoBehaviour
    {
        protected void SetInstance(T instance)
        {
            AccessibleObjectHolder<T>.SetInstance(instance);
        }

        protected void RemoveInstance(T instance)
        {
            AccessibleObjectHolder<T>.RemoveInstance(instance);
        }

        protected void SetError()
        {
            AccessibleObjectHolder<T>.SetError();
        }
    }

    public abstract class AccessibleMonoBehaviour<T1, T2> : BrakableMonoBehaviour
    {
        protected void SetInstance(T1 instance)
        {
            AccessibleObjectHolder<T1>.SetInstance(instance);
        }

        protected void RemoveInstance(T1 instance)
        {
            AccessibleObjectHolder<T1>.RemoveInstance(instance);
        }

        protected void SetInstance(T2 instance)
        {
            AccessibleObjectHolder<T2>.SetInstance(instance);
        }

        protected void RemoveInstance(T2 instance)
        {
            AccessibleObjectHolder<T2>.RemoveInstance(instance);
        }

        protected void SetInstance(T1 instance1, T2 instance2)
        {
            AccessibleObjectHolder<T1>.SetInstance(instance1);
            AccessibleObjectHolder<T2>.SetInstance(instance2);
        }

        protected void RemoveInstance(T1 instance1, T2 instance2)
        {
            AccessibleObjectHolder<T1>.RemoveInstance(instance1);
            AccessibleObjectHolder<T2>.RemoveInstance(instance2);
        }

        protected void SetError()
        {
            AccessibleObjectHolder<T1>.SetError();
            AccessibleObjectHolder<T2>.SetError();
        }
    }
}