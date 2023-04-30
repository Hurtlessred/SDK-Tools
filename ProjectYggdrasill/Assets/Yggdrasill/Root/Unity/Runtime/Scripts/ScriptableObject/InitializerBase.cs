using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill
{
    public interface IBuildSettings
    {
        bool EnableOverrideBuildSettings { get; }

        bool ForceSingleInstance { get; }
    }

    public abstract class InitializerBase : SingletonResource<InitializerBase>
    {
        #region Inspector

        [SerializeField]
        private bool m_AutoInitializeEnabled = true;

        public static bool AutoInitializeEnabled => Instance.m_AutoInitializeEnabled;

        [SerializeField]
        private bool m_DebugLogEnabled = default;

        public static bool DebugLogEnabled => Instance.m_DebugLogEnabled;

        #endregion

        protected abstract IBuildSettings BuildSettingsValue { get; }

        public static IBuildSettings BuildSettings => Instance.BuildSettingsValue;

        protected abstract UniTask OnInitializeSubsystemRegistrationOnceAsync();

        public static UniTask InitializeSubsystemRegistrationOnceAsync() => Instance.OnInitializeSubsystemRegistrationOnceAsync();

        protected abstract UniTask OnInitializeBeforeSceneLoadOnceAsync();

        public static UniTask InitializeBeforeSceneLoadOnceAsync() => Instance.OnInitializeBeforeSceneLoadOnceAsync();

        protected abstract UniTask OnInitializeAfterSceneLoadOnceAsync();

        public static UniTask InitializeAfterSceneLoadOnceAsync() => Instance.OnInitializeAfterSceneLoadOnceAsync();

        protected abstract UniTask OnPrepareTerminateAsync();

        public static UniTask PrepareTerminateOnceAsync() => Instance.OnPrepareTerminateAsync();

        protected abstract UniTask OnTerminateAsync();

        public static UniTask TerminateOnceAsync() => Instance.OnTerminateAsync();
    }
}