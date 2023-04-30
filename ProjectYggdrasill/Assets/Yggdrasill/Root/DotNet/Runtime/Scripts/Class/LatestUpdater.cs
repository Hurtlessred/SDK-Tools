using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Yggdrasill
{
    public class LatestUpdaterContainer<TOwner>
    {
        // T
        private static class UpdaterHolder<T>
        {
            public static LatestUpdater<T> Updater { get; } = new LatestUpdater<T>();
        }

        public void SetData<T>(T data)
        {
            UpdaterHolder<T>.Updater.SetData(data);
        }

        public void RepushData<T>()
        {
            UpdaterHolder<T>.Updater.RepushData();
        }

        public bool HasData<T>()
        {
            return UpdaterHolder<T>.Updater.HasData;
        }

        public T GetData<T>()
        {
            return UpdaterHolder<T>.Updater.GetData();
        }

        public void SetAction<T>(Action<T> action)
        {
            UpdaterHolder<T>.Updater.SetAction(action);
        }

        public void SetAsyncAction<T>(Func<T, UniTask> func)
        {
            UpdaterHolder<T>.Updater.SetAsyncAction(func);
        }

        public void Reset<T>()
        {
            UpdaterHolder<T>.Updater.Reset();
        }

        // T1, T2
        private static class UpdaterHolder<T1, T2>
        {
            public static LatestUpdater<T1, T2> Updater { get; } = new LatestUpdater<T1, T2>();
        }

        public void SetData<T1, T2>(T1 data1, T2 data2)
        {
            UpdaterHolder<T1, T2>.Updater.SetData(data1, data2);
        }

        public void SetData<T1, T2>(T1 data1)
        {
            UpdaterHolder<T1, T2>.Updater.SetData(data1);
        }

        public void SetData<T1, T2>(T2 data2)
        {
            UpdaterHolder<T1, T2>.Updater.SetData(data2);
        }

        public void RepushData<T1, T2>()
        {
            UpdaterHolder<T1, T2>.Updater.RepushData();
        }

        public bool HasData<T1, T2>()
        {
            return UpdaterHolder<T1, T2>.Updater.HasAllData;
        }

        public bool HasData1<T1, T2>()
        {
            return UpdaterHolder<T1, T2>.Updater.HasData1;
        }

        public bool HasData2<T1, T2>()
        {
            return UpdaterHolder<T1, T2>.Updater.HasData2;
        }

        public (T1, T2) GetData<T1, T2>()
        {
            return UpdaterHolder<T1, T2>.Updater.GetData();
        }

        public void SetAction<T1, T2>(Action<T1, T2> action)
        {
            UpdaterHolder<T1, T2>.Updater.SetAction(action);
        }

        public void SetAsyncAction<T1, T2>(Func<T1, T2, UniTask> func)
        {
            UpdaterHolder<T1, T2>.Updater.SetAsyncAction(func);
        }

        public void Reset<T1, T2>()
        {
            UpdaterHolder<T1, T2>.Updater.Reset();
        }
    }

    public class LatestUpdater<T>
    {
        private enum EUpdateType
        {
            UnInitialized,
            Action,
            AsyncAction,
        }

        public bool HasData { get; private set; }

        private T m_Data = default;
        private bool m_DirtyFlag = false;

        private bool m_UpdateEnabled = false;

        private EUpdateType m_UpdateType = EUpdateType.UnInitialized;
        private Action<T> m_Action = default;
        private Func<T, UniTask> m_AsyncAction = default;

        private CancellationTokenSource m_Cancellation = new CancellationTokenSource();

        private object m_Lock = new object();

        private async UniTask UpdateLoop(CancellationToken token)
        {
            try
            {
                while (m_UpdateEnabled)
                {
                    await UniTask.WaitUntil(() => m_DirtyFlag, cancellationToken:token);

                    T next;

                    lock (m_Lock)
                    {
                        next = m_Data;
                        m_DirtyFlag = false;
                    }

                    switch (m_UpdateType)
                    {
                        case EUpdateType.UnInitialized:
                            m_UpdateEnabled = false;
                            break;

                        case EUpdateType.Action:
                            m_Action(next);
                            break;

                        case EUpdateType.AsyncAction:
                            await m_AsyncAction(next);
                            break;
                    }
                }
            }
            catch (OperationCanceledException e)
            {
                Debug.Log($"Updater canceled : {e.Message}");
            }
        }

        public void SetData(T data)
        {
            lock (m_Lock)
            {
                m_Data = data;
                m_DirtyFlag = true;
                HasData = true;
            }
        }

        public void RepushData()
        {
            lock (m_Lock)
            {
                m_DirtyFlag = true;
            }
        }

        public T GetData()
        {
            return m_Data;
        }

        public void SetAction(Action<T> action)
        {
            m_Action = action;
            m_UpdateType = EUpdateType.Action;

            if (!m_UpdateEnabled)
            {
                m_UpdateEnabled = true;
                UpdateLoop(m_Cancellation.Token).Forget();
            }
        }

        public void SetAsyncAction(Func<T, UniTask> func)
        {
            m_AsyncAction = func;
            m_UpdateType = EUpdateType.AsyncAction;

            if (!m_UpdateEnabled)
            {
                m_UpdateEnabled = true;
                UpdateLoop(m_Cancellation.Token).Forget();
            }
        }

        public void Reset()
        {
            lock (m_Lock)
            {
                m_Cancellation = null;

                m_Data = default;
                m_DirtyFlag = false;
                HasData = false;

                m_UpdateEnabled = false;

                m_Action = null;
                m_AsyncAction = null;
                m_UpdateType = EUpdateType.UnInitialized;

                if (m_Cancellation != null)
                {
                    m_Cancellation.Cancel();
                }
            }
        }
    }

    public class LatestUpdater<T1, T2>
    {
        private enum EUpdateType
        {
            UnInitialized,
            Action,
            AsyncAction,
        }

        public bool HasAllData => HasData1 && HasData2;

        public bool HasData1 { get; private set; }
        public bool HasData2 { get; private set; }

        private T1 m_Data1 = default;
        private T2 m_Data2 = default;

        private bool m_DirtyFlag = false;

        private bool m_UpdateEnabled = false;

        private EUpdateType m_UpdateType = EUpdateType.UnInitialized;
        private Action<T1, T2> m_Action = default;
        private Func<T1, T2, UniTask> m_AsyncAction = default;

        private CancellationTokenSource m_Cancellation = new CancellationTokenSource();

        private object m_Lock = new object();

        private async UniTask UpdateLoop(CancellationToken token)
        {
            try
            {
                while (m_UpdateEnabled)
                {
                    await UniTask.WaitUntil(() => m_DirtyFlag, cancellationToken:token);

                    T1 next1;
                    T2 next2;

                    lock (m_Lock)
                    {
                        next1 = m_Data1;
                        next2 = m_Data2;
                        m_DirtyFlag = false;
                    }

                    switch (m_UpdateType)
                    {
                        case EUpdateType.UnInitialized:
                            m_UpdateEnabled = false;
                            break;

                        case EUpdateType.Action:
                            m_Action(next1, next2);
                            break;

                        case EUpdateType.AsyncAction:
                            await m_AsyncAction(next1, next2);
                            break;
                    }
                }
            }
            catch (OperationCanceledException e)
            {
                Debug.Log($"Updater canceled : {e.Message}");
            }
        }

        public void SetData(T1 data)
        {
            lock (m_Lock)
            {
                m_Data1 = data;
                HasData1 = true;
                if (HasAllData) { m_DirtyFlag = true; }
            }
        }

        public void SetData(T2 data)
        {
            lock (m_Lock)
            {
                m_Data2 = data;
                HasData2 = true;
                if (HasAllData) { m_DirtyFlag = true; }
            }
        }

        public void SetData(T1 data1, T2 data2)
        {
            lock (m_Lock)
            {
                m_Data1 = data1;
                m_Data2 = data2;
                HasData1 = true;
                HasData2 = true;
                if (HasAllData) { m_DirtyFlag = true; }
            }
        }

        public void RepushData()
        {
            lock (m_Lock)
            {
                if (HasAllData) { m_DirtyFlag = true; }
            }
        }

        public T1 GetData1()
        {
            return m_Data1;
        }

        public T2 GetData2()
        {
            return m_Data2;
        }

        public (T1, T2) GetData()
        {
            return (m_Data1, m_Data2);
        }

        public void SetAction(Action<T1, T2> action)
        {
            m_Action = action;
            m_UpdateType = EUpdateType.Action;

            if (!m_UpdateEnabled)
            {
                m_UpdateEnabled = true;
                UpdateLoop(m_Cancellation.Token).Forget();
            }
        }

        public void SetAsyncAction(Func<T1, T2, UniTask> func)
        {
            m_AsyncAction = func;
            m_UpdateType = EUpdateType.AsyncAction;

            if (!m_UpdateEnabled)
            {
                m_UpdateEnabled = true;
                UpdateLoop(m_Cancellation.Token).Forget();
            }
        }

        public void Reset()
        {
            lock (m_Lock)
            {
                if (m_Cancellation != null)
                {
                    m_Cancellation.Cancel();
                }

                m_Cancellation = null;

                m_Data1 = default;
                m_Data2 = default;
                m_DirtyFlag = false;

                HasData1 = false;
                HasData2 = false;

                m_UpdateEnabled = false;

                m_Action = null;
                m_AsyncAction = null;
                m_UpdateType = EUpdateType.UnInitialized;
            }
        }
    }
}