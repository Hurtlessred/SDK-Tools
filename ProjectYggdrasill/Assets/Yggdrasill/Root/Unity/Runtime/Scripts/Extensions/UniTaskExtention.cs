using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill.Extensions
{
    public static class UniTaskHelper
    {
        private static Dictionary<Component, CancellationTokenSource> s_DictionaryComponentTokenSource = new Dictionary<Component, CancellationTokenSource>();

        public static CancellationToken OnDestroyAsCancellation(this Component component)
        {
            CancellationTokenSource source;

            if (!s_DictionaryComponentTokenSource.TryGetValue(component, out source))
            {
                source = new CancellationTokenSource();
                component.OnDestroyAsObservable().Subscribe(_ => OnDestroy(component));
                s_DictionaryComponentTokenSource.Add(component, source);
            }

            return source.Token;
        }

        private static void OnDestroy(Component component)
        {
            if (s_DictionaryComponentTokenSource.TryGetValue(component, out var source))
            {
                source.Cancel();
                s_DictionaryComponentTokenSource.Remove(component);
            }
        }

        public static UniTask WithCancelOnDestroy(this UniTask task, Component component)
        {
            return task.AttachExternalCancellation(component.GetCancellationTokenOnDestroy());
        }

        public static UniTask<T> WithCancelOnDestroy<T>(this UniTask<T> task, Component component)
        {
            return task.AttachExternalCancellation(component.GetCancellationTokenOnDestroy());
        }

        private static Dictionary<IDisposable, CancellationTokenSource> s_DictionaryDisposableTokenSource = new Dictionary<IDisposable, CancellationTokenSource>();

        public static CancellationToken OnDisposeAsCancellation(this IDisposableEx disposable)
        {
            CancellationTokenSource source;

            if (!s_DictionaryDisposableTokenSource.TryGetValue(disposable, out source))
            {
                source = new CancellationTokenSource();
                disposable.OnDispose.ToObservable().Subscribe(_ => OnDispose(disposable));
                s_DictionaryDisposableTokenSource.Add(disposable, source);
            }

            return source.Token;
        }

        private static void OnDispose(IDisposableEx disposable)
        {
            if (s_DictionaryDisposableTokenSource.TryGetValue(disposable, out var source))
            {
                source.Cancel();
                s_DictionaryDisposableTokenSource.Remove(disposable);
            }
        }

        public static UniTask WithCancelOnDispose(this UniTask task, IDisposableEx disposable)
        {
            return task.AttachExternalCancellation(disposable.OnDisposeAsCancellation());
        }

        public static UniTask<T> WithCancelOnDispose<T>(this UniTask<T> task, IDisposableEx disposable)
        {
            return task.AttachExternalCancellation(disposable.OnDisposeAsCancellation());
        }
    }
}
