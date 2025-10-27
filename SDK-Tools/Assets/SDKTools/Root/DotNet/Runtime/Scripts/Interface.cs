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

    // IEventBus
    public interface IEventReader<TData>
    {
        public IDisposable Read(Action<TData> action);
    }

    public interface IEventWriter<TData>
    {
        public void Write(TData data);
    }

    public interface IEventBus<TData> : IEventReader<TData>, IEventWriter<TData>
    {

    }

    public interface IEventProperty<TData> : IEventBus<TData>
    {
        TData Value { get; }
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
