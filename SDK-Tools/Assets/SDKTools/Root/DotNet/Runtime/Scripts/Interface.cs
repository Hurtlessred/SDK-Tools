using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

namespace SDKTools
{
    public interface IBrakable
    {
        string name { get; }

        void OnBrake();
    }

    public interface IHasDisposer
    {
        ICollection<IDisposable> Disposer { get; }
    }

    public interface IDisposableEx : IDisposable, IHasDisposer
    {
        string Name { get; }

        UniTask OnDispose { get; }
        CancellationToken CancelOnDisposing { get; }

        bool Disposed { get; }
    }

	// SimpleRegistry
	public interface ISimpleRegistry<TRegisterable>
    {
        public bool RequestRegister(TRegisterable registerable);
        public bool RequestUnregister(TRegisterable registerable);
    }

    public interface ISimpleRegisterable<TRegistry>
    {
        public void OnRegistered(TRegistry registry);
        public void OnUnregistered(TRegistry registry);
    }

    // ManageableRegistry
    public interface IManageableRegistry
    {
        public void ApproveAllRegistrationRequests();
        public void RejectAllRegistrationRequests();

        public void ApproveAllUnregistrationRequests();
        public void RejectAllUnregistrationRequests();
    }

    // ManagedRegistry
    public interface IRegisterer
    {
        public Type RegistererType { get; }
    }

    public interface IManagedRegistry<TRegisterable>
    {
        public bool RequestRegister(IRegisterer registerer, TRegisterable registerable);
        public bool RequestUnregister(IRegisterer registerer, TRegisterable registrable);
    }

    public interface IManagedRegisterable<TRegistry>
    {
        public bool OnRegistering(IRegisterer registerer, TRegistry registry);
        public bool OnUnregistering(IRegisterer registerer, TRegistry registry);

        public void OnRegistered(IRegisterer registerer, TRegistry registry);
        public void OnUnregistered(IRegisterer registerer, TRegistry registry);
    }
}
