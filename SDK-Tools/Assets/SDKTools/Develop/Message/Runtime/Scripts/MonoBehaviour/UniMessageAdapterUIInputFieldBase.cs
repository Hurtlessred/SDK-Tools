using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools.Message
{
    public abstract class UniMessageAdapterUIInputFieldBase : UIBehaviour, IUniMessageIO
    {
        public abstract (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value);

        public abstract IObserver<TData> RegisterAsReceiver<TData>(string name, TData value);

        public abstract IObservable<TData> RegisterAsSender<TData>(string name, TData value);
    }
}