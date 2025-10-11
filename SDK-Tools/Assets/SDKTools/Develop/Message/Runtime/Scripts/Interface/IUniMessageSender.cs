using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace SDKTools.Message
{
	public interface IUniMessageSender
	{
        IObservable<TData> RegisterAsSender<TData>(string name, TData value);
    }
}
