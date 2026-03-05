using System;
using System.Collections.Generic;

namespace SDKTools
{
    public static class DisposableExtensions
    {
        public static IDisposable AddTo(this IDisposable disposable, ICollection<IDisposable> collection)
        {
            collection.Add(disposable);

            return disposable;
        }
    }
}