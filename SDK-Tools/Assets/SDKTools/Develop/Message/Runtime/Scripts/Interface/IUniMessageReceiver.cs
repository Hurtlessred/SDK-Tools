using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace SDKTools.Message
{
	public interface IUniMessageReceiver
	{
        IObserver<TData> RegisterAsReceiver<TData>(string name, TData value);
    }
}
