using System;

namespace Yggdrasill.Develop
{
    public interface IUniConsole
    {
        ResultOutput<TData> GetOutput<TData>(string name, TData initial);

        ResultOutput<TData> GetOutput<TData>(string name, TData initial, ICustom custom);

        ResultInput<TData> GetInput<TData>(string name, TData initial);

        ResultInput<TData> GetInput<TData>(string name, TData initial, ICustom custom);

        ResultIO<TData> GetIO<TData>(string name, TData initial);

        ResultIO<TData> GetIO<TData>(string name, TData initial, ICustom custom);

        IObserver<TData> GetObserver<TData>(string name);

        IObservable<TData> GetObservable<TData>(string name);

        void SendMessage<TData>(string name, TData initial);
    }
}