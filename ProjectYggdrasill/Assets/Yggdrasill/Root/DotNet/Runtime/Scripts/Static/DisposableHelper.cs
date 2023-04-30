using System;

namespace Yggdrasill
{
    public static class DisposableHelper
    {
        public static void DisposeAndNull(ref IDisposable disposable)
        {
            if (disposable != null)
            {
                disposable.Dispose();
                disposable = null;
            }
        }
    }
}