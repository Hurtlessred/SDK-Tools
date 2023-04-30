using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UniRx;
using UnityEngine;

namespace Yggdrasill.Develop
{
    public sealed class UniConsoleStab : AccessibleClass<IUniConsole>, IUniConsole
    {
        public override void OnBrake()
        {
        }

        #region Static

        private static class SubjectHolder<T>
        {
            public static SubjectStub<T> Stream { get; } = new SubjectStub<T>();
        }

        public static IManageable Generate()
        {
            var instance = new UniConsoleStab();

            SetInstance(instance);

            return instance;
        }

        #endregion

        private UniConsoleItmeStub m_UniConsoleItemStab = new UniConsoleItmeStub();

        IObservable<TData> IUniConsole.GetObservable<TData>(string name)
        {
            return SubjectHolder<TData>.Stream;
        }

        IObserver<TData> IUniConsole.GetObserver<TData>(string name)
        {
            return SubjectHolder<TData>.Stream;
        }

        ResultInput<TData> IUniConsole.GetInput<TData>(string name, TData value)
        {
            return new ResultInput<TData>(m_UniConsoleItemStab, SubjectHolder<TData>.Stream);
        }

        ResultInput<TData> IUniConsole.GetInput<TData>(string name, TData value, ICustom custom)
        {
            return new ResultInput<TData>(m_UniConsoleItemStab, SubjectHolder<TData>.Stream);
        }

        ResultOutput<TData> IUniConsole.GetOutput<TData>(string name, TData value)
        {
            return new ResultOutput<TData>(m_UniConsoleItemStab, SubjectHolder<TData>.Stream);
        }

        ResultOutput<TData> IUniConsole.GetOutput<TData>(string name, TData value, ICustom custom)
        {
            return new ResultOutput<TData>(m_UniConsoleItemStab, SubjectHolder<TData>.Stream);
        }

        ResultIO<TData> IUniConsole.GetIO<TData>(string name, TData value)
        {
            return new ResultIO<TData>(m_UniConsoleItemStab, SubjectHolder<TData>.Stream, SubjectHolder<TData>.Stream);
        }

        ResultIO<TData> IUniConsole.GetIO<TData>(string name, TData value, ICustom custom)
        {
            return new ResultIO<TData>(m_UniConsoleItemStab, SubjectHolder<TData>.Stream, SubjectHolder<TData>.Stream);
        }

        void IUniConsole.SendMessage<TData>(string name, TData value) { }

        protected override UniTask OnInitializeAsync()
        {
            return UniTask.CompletedTask;
        }

        protected override UniTask OnTerminateAsync()
        {
            return UniTask.CompletedTask;
        }

        protected override void OnDisposeManaged()
        {
            base.OnDisposeManaged();

            RemoveInstance(this);
        }
    }

    public class DisposableStub : IDisposable
    {
        public void Dispose() { }
    }

    public class SubjectStub<T> : ISubject<T>
    {
        private static DisposableStub s_DisposableStab = new DisposableStub();

        public void OnCompleted() { }

        public void OnError(Exception error) { }

        public void OnNext(T value) { }

        public IDisposable Subscribe(IObserver<T> observer)
        {
            return s_DisposableStab;
        }
    }

    public class UniConsoleItmeStub : IUniConsoleItem
    {
        public Color Color { get; set; } = Color.white;

        private static class SubjectHolder<T>
        {
            public static SubjectStub<T> Stream { get; } = new SubjectStub<T>();
        }

        private UniTaskCompletionSource m_Disposing = new UniTaskCompletionSource();

        public IObserver<TData> Initialize<TData>(string name)
        {
            return SubjectHolder<TData>.Stream;
        }

        public IObserver<TData> Initialize<TData>(string name, UniConsoleCustoms.IUIGraph custom)
        {
            return SubjectHolder<TData>.Stream;
        }

        public UniTask OnDisposing => m_Disposing.Task;
        public bool Disposed => m_Disposing.Task.Status != UniTaskStatus.Pending;

        public void Dispose()
        {
            m_Disposing.TrySetResult();
        }
    }
}