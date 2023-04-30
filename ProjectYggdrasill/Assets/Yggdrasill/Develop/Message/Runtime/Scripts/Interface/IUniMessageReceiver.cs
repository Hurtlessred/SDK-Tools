using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill.Message
{
	public interface IUniMessageReceiver
	{
        IObserver<TData> RegisterAsReceiver<TData>(string name, TData value);
    }
}
