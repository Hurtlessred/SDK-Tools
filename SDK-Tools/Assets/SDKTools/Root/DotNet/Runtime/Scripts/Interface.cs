using System;
using System.Collections.Generic;
using System.Threading;


namespace SDKTools
{
    // Brakable
    public interface IBrakable
    {
        string name { get; }

        void OnBrake();
    }

    // EventBus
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
    /// <summary>
    /// シンプルな登録システムを提供するインターフェース
    /// </summary>
    /// <typeparam name="TRegisterable">登録可能なオブジェクトの型</typeparam>
    public interface ISimpleRegistry<TRegisterable>
    {
        /// <summary>
        /// オブジェクトの登録を要求します
        /// </summary>
        /// <param name="registerable">登録するオブジェクト</param>
        /// <returns>登録が受理された場合はtrue、それ以外はfalse</returns>
        public bool RequestRegister(TRegisterable registerable);

        /// <summary>
        /// オブジェクトの登録解除を要求します
        /// </summary>
        /// <param name="registerable">登録解除するオブジェクト</param>
        /// <returns>登録解除が受理された場合はtrue、それ以外はfalse</returns>
        public bool RequestUnregister(TRegisterable registerable);
    }

    /// <summary>
    /// registryに登録可能なオブジェクトのインターフェース
    /// </summary>
    /// <typeparam name="TRegistry">登録先のregistryの型</typeparam>
    public interface ISimpleRegisterable<TRegistry>
    {
        /// <summary>
        /// オブジェクトがregistryに登録されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録先のregistry</param>
        public void OnRegistered(TRegistry registry);

        /// <summary>
        /// オブジェクトがregistryから登録解除されたときに呼び出されます
        /// </summary>
        /// <param name="registry">登録解除されたregistry</param>
        public void OnUnregistered(TRegistry registry);
    }

    // ManageableRegistry
    /// <summary>
    /// 登録リクエストの承認・却下を管理できるregistryのインターフェース
    /// </summary>
    public interface IManageableRegistry
    {
        /// <summary>
        /// すべての登録リクエストを承認します
        /// </summary>
        public void ApproveAllRegistrationRequests();

        /// <summary>
        /// すべての登録リクエストを却下します
        /// </summary>
        public void RejectAllRegistrationRequests();

        /// <summary>
        /// すべての登録解除リクエストを承認します
        /// </summary>
        public void ApproveAllUnregistrationRequests();

        /// <summary>
        /// すべての登録解除リクエストを却下します
        /// </summary>
        public void RejectAllUnregistrationRequests();
    }

    // ManagedRegistry
    /// <summary>
    /// Registererを識別するインターフェース
    /// </summary>
    public interface IRegisterer
    {
        /// <summary>
        /// Registererの型を取得します
        /// </summary>
        public Type RegistererType { get; }
    }

    /// <summary>
    /// registererによる管理を伴う登録システムを提供するインターフェース
    /// </summary>
    /// <typeparam name="TRegisterable">登録可能なオブジェクトの型</typeparam>
    public interface IManagedRegistry<TRegisterable>
    {
        /// <summary>
        /// registererを指定してオブジェクトの登録を要求します
        /// </summary>
        /// <param name="registerer">登録を要求するregisterer</param>
        /// <param name="registerable">登録するオブジェクト</param>
        /// <returns>登録が受理された場合はtrue、それ以外はfalse</returns>
        public bool RequestRegister(IRegisterer registerer, TRegisterable registerable);

        /// <summary>
        /// registererを指定してオブジェクトの登録解除を要求します
        /// </summary>
        /// <param name="registerer">登録解除を要求するregisterer</param>
        /// <param name="registrable">登録解除するオブジェクト</param>
        /// <returns>登録解除が受理された場合はtrue、それ以外はfalse</returns>
        public bool RequestUnregister(IRegisterer registerer, TRegisterable registrable);
    }

    /// <summary>
    /// 管理されたregistryに登録可能なオブジェクトのインターフェース
    /// </summary>
    /// <typeparam name="TRegistry">登録先のregistryの型</typeparam>
    public interface IManagedRegisterable<TRegistry>
    {
        /// <summary>
        /// オブジェクトが登録される前に呼び出されます
        /// </summary>
        /// <param name="registerer">登録を要求するregisterer</param>
        /// <param name="registry">登録先のregistry</param>
        /// <returns>登録を許可する場合はtrue、拒否する場合はfalse</returns>
        public bool OnRegistering(IRegisterer registerer, TRegistry registry);

        /// <summary>
        /// オブジェクトが登録解除される前に呼び出されます
        /// </summary>
        /// <param name="registerer">登録解除を要求するregisterer</param>
        /// <param name="registry">登録解除されるregistry</param>
        /// <returns>登録解除を許可する場合はtrue、拒否する場合はfalse</returns>
        public bool OnUnregistering(IRegisterer registerer, TRegistry registry);

        /// <summary>
        /// オブジェクトがregistryに登録されたときに呼び出されます
        /// </summary>
        /// <param name="registerer">登録を要求したregisterer</param>
        /// <param name="registry">登録先のregistry</param>
        public void OnRegistered(IRegisterer registerer, TRegistry registry);

        /// <summary>
        /// オブジェクトがregistryから登録解除されたときに呼び出されます
        /// </summary>
        /// <param name="registerer">登録解除を要求したregisterer</param>
        /// <param name="registry">登録解除されたregistry</param>
        public void OnUnregistered(IRegisterer registerer, TRegistry registry);
    }
}
