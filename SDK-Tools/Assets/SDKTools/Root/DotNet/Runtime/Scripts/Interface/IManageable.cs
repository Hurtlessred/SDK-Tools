using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace SDKTools
{
    public interface IHasDisposer
    {
        ICollection<IDisposable> Disposer { get; }
    }

    public interface IDisposableEx : IDisposable, IHasDisposer
    {
        string Name { get; }

        UniTask OnDispose { get; }
        CancellationToken CancelOnDisposing { get; }

        bool Disposed { get; }
    }
}