using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill.Message
{
    public interface IUniMessageIO : IUniMessageSender, IUniMessageReceiver
    {
        (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value);
    }
}