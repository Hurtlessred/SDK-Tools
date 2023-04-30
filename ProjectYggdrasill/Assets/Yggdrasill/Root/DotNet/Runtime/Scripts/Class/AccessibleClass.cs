using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
{
    public abstract class AccessibleClass<T> : ManageableObject, IBrakable
    {
        #region IBrakable

        string IBrakable.name => typeof(T).Name;

        public abstract void OnBrake();

        #endregion

        protected static void SetInstance(T instance)
        {
            AccessibleObjectHolder<T>.SetInstance(instance);
        }

        protected static void SetError()
        {
            AccessibleObjectHolder<T>.SetError();
        }

        protected static void RemoveInstance(T instance)
        {
            AccessibleObjectHolder<T>.RemoveInstance(instance);
        }
    }

    public abstract class AccessibleClass<T1, T2> : ManageableObject, IBrakable
    {
        #region IBrakable

        string IBrakable.name => $"{typeof(T1).Name} & {typeof(T2).Name}";

        public abstract void OnBrake();

        #endregion

        protected static void SetInstance(T1 instance)
        {
            AccessibleObjectHolder<T1>.SetInstance(instance);
        }

        protected static void RemoveInstance(T1 instance)
        {
            AccessibleObjectHolder<T1>.RemoveInstance(instance);
        }

        protected static void SetInstance(T2 instance)
        {
            AccessibleObjectHolder<T2>.SetInstance(instance);
        }

        protected static void RemoveInstance(T2 instance)
        {
            AccessibleObjectHolder<T2>.RemoveInstance(instance);
        }

        protected static void SetInstance(T1 instance1, T2 instance2)
        {
            AccessibleObjectHolder<T1>.SetInstance(instance1);
            AccessibleObjectHolder<T2>.SetInstance(instance2);
        }

        protected static void RemoveInstance(T1 instance1, T2 instance2)
        {
            AccessibleObjectHolder<T1>.RemoveInstance(instance1);
            AccessibleObjectHolder<T2>.RemoveInstance(instance2);
        }
    }
}