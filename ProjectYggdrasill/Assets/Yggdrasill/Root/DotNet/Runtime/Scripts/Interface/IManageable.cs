using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Yggdrasill
{
    public interface IInitializable
    {
        UniTask OnInitializationStart { get; }
        UniTask OnInitializationEnd { get; }

        bool Initialized { get; }

        UniTask InitializeAsync();
    }

    public interface ITerminatable
    {
        UniTask OnTerminationStart { get; }
        UniTask OnTerminationEnd { get; }

        bool Terminated { get; }

        UniTask TerminateAsync();
    }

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

    public interface IManageable : IInitializable, ITerminatable, IDisposableEx
    {
        //string Name { get; }
    }

    public static class ManagebleHelper
    {
        public static T AddTo<T>(this T disposable, IHasDisposer target) where T : IDisposableEx
        {
            if (disposable == null)
            {
                throw new ArgumentNullException("disposable");
            }

            if (target == null)
            {
                throw new ArgumentNullException("target");
            }

            target.Disposer.Add(disposable);
            return disposable;
        }
    }
}