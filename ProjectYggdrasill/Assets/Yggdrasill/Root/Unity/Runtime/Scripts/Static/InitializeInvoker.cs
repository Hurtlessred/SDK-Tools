using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
//using System.Threading.Tasks;
using UnityEngine;

namespace Yggdrasill
{
    public static class InitializeInvoker
    {
        private static object m_Lock = new object();

        private static bool m_SubsystemRegistrationInitialized = false;
        private static bool m_BeforeSceneLoadInitialized = false;
        private static bool m_AfterSceneLoadInitialized = false;
        private static bool m_Terminating = false;

        private static SemaphoreSlim m_Semaphore = new SemaphoreSlim(1, 1);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void SubsystemRegistration()
        {
            if (!InitializerBase.IsExist || !InitializerBase.AutoInitializeEnabled) { return; }

            SubsystemRegistrationOnceAsync().Forget();
        }

        private static async UniTask SubsystemRegistrationOnceAsync()
        {
            lock (m_Lock)
            {
                if (m_SubsystemRegistrationInitialized) { return; }

                m_SubsystemRegistrationInitialized = true;
            }

            try
            {
                await m_Semaphore.WaitAsync();

                await InitializerBase.InitializeSubsystemRegistrationOnceAsync();
            }
            finally
            {
                m_Semaphore.Release();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BeforeSceneLoad()
        {
            if (!InitializerBase.IsExist || !InitializerBase.AutoInitializeEnabled) { return; }

            BeforeSceneLoadOnceAsync().Forget();
        }


        private static async UniTask BeforeSceneLoadOnceAsync()
        {
            lock (m_Lock)
            {
                if (m_BeforeSceneLoadInitialized) { return; }

                m_BeforeSceneLoadInitialized = true;
            }

            try
            {
                await m_Semaphore.WaitAsync();

                await InitializerBase.InitializeBeforeSceneLoadOnceAsync();
            }
            finally
            {
                m_Semaphore.Release();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            if (!InitializerBase.IsExist || !InitializerBase.AutoInitializeEnabled) { return; }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged += PlayModeStateChanged;
#else
            Application.wantsToQuit += Application_wantsToQuit;
#endif

            AfterSceneLoadOnceAsync().Forget();
        }

        private static async UniTask AfterSceneLoadOnceAsync()
        {
            lock (m_Lock)
            {
                if (m_AfterSceneLoadInitialized) { return; }

                m_AfterSceneLoadInitialized = true;
            }

            try
            {
                await m_Semaphore.WaitAsync();

                await InitializerBase.InitializeAfterSceneLoadOnceAsync();
            }
            finally
            {
                m_Semaphore.Release();
            }
        }

#if UNITY_EDITOR
        private static void PlayModeStateChanged(UnityEditor.PlayModeStateChange state)
        {
            if (state != UnityEditor.PlayModeStateChange.ExitingPlayMode) { return; }

            UnityEditor.EditorApplication.playModeStateChanged -= PlayModeStateChanged;
            Debug.Log($"Remove EditorApplication.playModeStateChanged");

            TerminateOnceAsync().Forget();

            Debug.Log($"Exit PlayModeStateChanged");
        }
#else
        private static bool Application_wantsToQuit()
        {
            Application.wantsToQuit -= Application_wantsToQuit;
            Debug.Log($"Remove Application.wantsToQuit");

            TerminateOnceAsync().Forget();

            Debug.Log($"Exit Application.wantsToQuit");
            return false;
        }
#endif

        public static async UniTask TerminateOnceAsync()
        {
            if (!InitializerBase.IsExist) { return; }

            lock (m_Lock)
            {
                if (m_Terminating) { return; }

                m_Terminating = true;
            }

            await UniTask.Yield();

            try
            {
                await InitializerBase.PrepareTerminateOnceAsync();

                await m_Semaphore.WaitAsync();

                await InitializerBase.TerminateOnceAsync();
            }
            finally
            {
                m_Semaphore.Release();

#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Debug.Log($"Application.Quit()");
                Application.Quit();
#endif
            }
        }
    }

}
