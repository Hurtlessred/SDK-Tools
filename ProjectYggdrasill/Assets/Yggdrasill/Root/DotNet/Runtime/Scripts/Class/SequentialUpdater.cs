using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Yggdrasill
{
    public class SequentialUpdaterContainer<TOwner>
    {
        private static class UpdaterHolder<T>
        {
            public static SequentialUpdater<T> Updater { get; } = new SequentialUpdater<T>();
        }

        public void SetData<T>(T data)
        {
            UpdaterHolder<T>.Updater.SetData(data);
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
    }

    public class SequentialUpdater<T>
    {
        private enum EUpdateType
        {
            UnInitialized,
            Action,
            AsyncAction,
        }

        private Queue<T> m_Queue = new Queue<T>();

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
                    if (m_Queue.Count == 0)
                    {
                        await UniTask.WaitUntil(() => m_Queue.Count > 0, cancellationToken:token);
                    }

                    T next;

                    lock(m_Lock)
                    {
                        next = m_Queue.Dequeue();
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
            m_Queue.Enqueue(data);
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
                if (m_Cancellation != null)
                {
                    m_Cancellation.Cancel();
                }

                m_Cancellation = new CancellationTokenSource();

                if (m_Queue != null)
                {
                    m_Queue.Clear();
                }

                m_UpdateEnabled = false;

                m_Action = null;
                m_AsyncAction = null;
                m_UpdateType = EUpdateType.UnInitialized;
            }
        }
    }
}