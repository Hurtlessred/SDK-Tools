using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;

namespace SDKTools
{
    public interface IAccessibleCycle<T>
    {
        UniTask<Result<T>> OnInitialized { get; }
        bool Initialized { get; }

        UniTask OnTerminated { get; }
        bool Terminated { get; }

        UniTask OnReset { get; }
    }
}
