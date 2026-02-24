using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools.Message
{
    public abstract class UniMessageAdapterUIInputFieldBase : UIBehaviour, IUniMessageIO
    {
        public abstract IEventReader<TData> RegisterAsSender<TData>(string name, TData value);

        public abstract IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData value);

        public abstract (IEventReader<TData>, IEventWriter<TData>) RegisterAsIO<TData>(string name, TData value);
    }
}