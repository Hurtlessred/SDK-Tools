using SDKTools.Message;
using System;
using System.Collections.Generic;
using UnityEngine;


namespace SDKTools.Message
{
    public interface IUniMessageSender
    {
        IEventReader<TData> RegisterAsSender<TData>(string name, TData value);
    }

    public interface IUniMessageReceiver
    {
		IEventWriter<TData> RegisterAsReceiver<TData>(string name, TData value);
    }

    public interface IUniMessageIO : IUniMessageSender, IUniMessageReceiver
    {
        (IEventReader<TData>, IEventWriter<TData>) RegisterAsIO<TData>(string name, TData value);
    }
}
