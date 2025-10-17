using SDKTools.Message;
using System;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.Message
{
    public interface IUniMessageSender
    {
        IObservable<TData> RegisterAsSender<TData>(string name, TData value);
    }

    public interface IUniMessageReceiver
    {
        IObserver<TData> RegisterAsReceiver<TData>(string name, TData value);
    }

    public interface IUniMessageIO : IUniMessageSender, IUniMessageReceiver
    {
        (IObservable<TData>, IObserver<TData>) RegisterAsIO<TData>(string name, TData value);
    }
}
