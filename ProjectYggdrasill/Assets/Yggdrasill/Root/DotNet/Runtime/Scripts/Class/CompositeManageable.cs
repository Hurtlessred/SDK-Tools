using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
{
    public class CompositeManageable : HashSet<IManageable>, IDisposable
    {
        public UniTask InitializeAsync()
        {
            return UniTask.WhenAll(this.Select(x => x.InitializeAsync()));
        }

        public UniTask TerminateAsync()
        {
            return UniTask.WhenAll(this.Select(x => x.TerminateAsync()));
        }

        private bool disposed = false;

        public void Dispose()
        {
            if (disposed) { return; }

            foreach(var manageable in this)
            {
                manageable.Dispose();
            }

            Clear();

            disposed = true;
        }
    }
}