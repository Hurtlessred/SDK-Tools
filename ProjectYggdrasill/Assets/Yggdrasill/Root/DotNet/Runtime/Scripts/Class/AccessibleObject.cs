using Cysharp.Threading.Tasks;
using System;
using UniRx;

namespace Yggdrasill
{
    public class AccessibleCycle<T> : IAccessibleCycle<T>
    {
        public UniTaskCompletionSource<Result<T>> InitializedSource { get; } = new UniTaskCompletionSource<Result<T>>();
        public UniTaskCompletionSource TerminatedSource { get; } = new UniTaskCompletionSource();
        public UniTaskCompletionSource ResetSource { get; } = new UniTaskCompletionSource();

        public UniTask<Result<T>> OnInitialized => InitializedSource.Task;
        public bool Initialized => InitializedSource.Task.Status == UniTaskStatus.Succeeded;

        public UniTask OnTerminated => TerminatedSource.Task;
        public bool Terminated => TerminatedSource.Task.Status == UniTaskStatus.Succeeded;

        public UniTask OnReset => ResetSource.Task;
    }

    public static class AccessibleObjectHolder<T>
    {
        private static readonly Subject<T> m_Enabled = new Subject<T>();
        public static IObservable<T> OnEnabled => m_Enabled;

        private static readonly Subject<T> m_Disabled = new Subject<T>();
        public static IObservable<T> OnDisabled => m_Disabled;

        private static T m_Instance;
        public static T Instance => m_Instance;

        public static AccessibleCycle<T> AccessibleCycle { get; private set; }

        static AccessibleObjectHolder()
        {
            Reset();
        }

        private static void Reset()
        {
            m_Instance = default;

            if (AccessibleCycle != null)
            {
                var cycle = AccessibleCycle;

                AccessibleCycle = new AccessibleCycle<T>();

                cycle.ResetSource.TrySetResult();
            }
            else
            {
                AccessibleCycle = new AccessibleCycle<T>();
            }
        }

        public static void SetInstance(T instance)
        {
            if (Instance == null)
            {
                m_Instance = instance;

                AccessibleCycle.InitializedSource.TrySetResult(new Result<T>(instance));

                m_Enabled.OnNext(instance);
            }
            else
            {
                UnityEngine.Debug.LogError($"Instance of {typeof(T).Name} you tried to set is already exist");
            }

            if (instance is IBrakable brakable)
            {
                BrakableCash.Add(brakable);
            }

            //Debug.Log($"AccessibleClass<{typeof(T).Name}> initialized.");
        }

        public static void SetError()
        {
            AccessibleCycle.InitializedSource.TrySetResult(Result<T>.Invalid);
        }

        public static void RemoveInstance(T instance)
        {
            // UnityEngine.Debug.Log($"RemoveInstance : {typeof(T).Name}");

            if (instance is IBrakable brakable)
            {
                BrakableCash.Remove(brakable);
            }

            if (Instance == null)
            {
                UnityEngine.Debug.LogError($"Instance of {typeof(T).Name} you tried to remove is not set");
            }
            else if (Instance.Equals(instance))
            {
                m_Instance = default;

                AccessibleCycle.TerminatedSource.TrySetResult();

                m_Disabled.OnNext(instance);
            }
            else
            {
                UnityEngine.Debug.LogError($"Instance of {typeof(T).Name} you tried to remove is not given one");
            }

            Reset();

            //Debug.Log($"AccessibleClass<{typeof(T).Name}> terminated.");
        }
    }

    public abstract class AccessibleObjectAccessor<T>
    {
        protected static bool DebugLogEnabled { get; set; } = false; 

        public static IObservable<T> OnEnabled => AccessibleObjectHolder<T>.OnEnabled;
        public static IObservable<T> OnDisabled => AccessibleObjectHolder<T>.OnDisabled;

        public static T Instance => AccessibleObjectHolder<T>.Instance;

        private static IAccessibleCycle<T> AccessibleCycle => AccessibleObjectHolder<T>.AccessibleCycle;

        public static UniTask<Result<T>> OnInitialized => AccessibleObjectHolder<T>.AccessibleCycle.OnInitialized;
        public static bool Initialized => AccessibleObjectHolder<T>.AccessibleCycle.Initialized;

        //private static UniTask OnTerminated => AccessibleObjectHolder<T>.AccessibleCycle.OnTerminated;
        public static bool Terminated => AccessibleObjectHolder<T>.AccessibleCycle.Terminated;

        //private static UniTask OnReset => AccessibleObjectHolder<T>.AccessibleCycle.OnReset;

        public static bool IsValid
        {
            get
            {
                var result = Instance != null && Initialized && !Terminated;
                if (DebugLogEnabled && result == false) { UnityEngine.Debug.LogWarning($"{typeof(T).Name} access failed / IsExsist : {Instance != null} / Initialized : {Initialized} / Terminated : {Terminated}"); }
                return result;
            }
        }

        public static IDisposable RegisterAction(Action<T> enabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(x => enabled(x)).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Func<T, UniTask> enabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(async x => await enabled(x)).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Action<T> enabled, Action<T> disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(x => enabled(x)).AddTo(disposable);
            OnDisabled.Subscribe(x => disabled(x)).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Func<T, UniTask> enabled, Action<T> disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(async x => await enabled(x)).AddTo(disposable);
            OnDisabled.Subscribe(x => disabled(x)).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Action<T> enabled, Func<T, UniTask> disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(x => enabled(x)).AddTo(disposable);
            OnDisabled.Subscribe(async x => await disabled(x)).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Func<T, UniTask> enabled, Func<T, UniTask> disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(async x => await enabled(x)).AddTo(disposable);
            OnDisabled.Subscribe(async x => await disabled(x)).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Action<T> enabled, Action disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(x => enabled(x)).AddTo(disposable);
            OnDisabled.Subscribe(_ => disabled()).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Func<T, UniTask> enabled, Func<UniTask> disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(Instance); }
            OnEnabled.Subscribe(async x => await enabled(x)).AddTo(disposable);
            OnDisabled.Subscribe(async _ => await disabled()).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Action enabled, Action disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(); }
            OnEnabled.Subscribe(_ => enabled()).AddTo(disposable);
            OnDisabled.Subscribe(_ => disabled()).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Func<UniTask> enabled, Action disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(); }
            OnEnabled.Subscribe(async _ => await enabled ()).AddTo(disposable);
            OnDisabled.Subscribe(_ => disabled()).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Action enabled, Func<UniTask> disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(); }
            OnEnabled.Subscribe(_ => enabled()).AddTo(disposable);
            OnDisabled.Subscribe(async _ => await disabled()).AddTo(disposable);

            return disposable;
        }

        public static IDisposable RegisterAction(Func<UniTask> enabled, Func<UniTask> disabled)
        {
            var disposable = new CompositeDisposable();

            if (IsValid) { enabled(); }
            OnEnabled.Subscribe(async _ => await enabled()).AddTo(disposable);
            OnDisabled.Subscribe(async _ => await disabled()).AddTo(disposable);

            return disposable;
        }
    }
}