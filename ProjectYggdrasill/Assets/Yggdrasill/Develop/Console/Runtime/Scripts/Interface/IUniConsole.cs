using System;

namespace Yggdrasill.Develop
{
    public interface IUniConsole
    {
        ResultOutput<TData> Output<TData>(string name, TData value);

        ResultOutput<TData> Output<TData>(string name, TData value, ICustom custom);

        ResultInput<TData> Input<TData>(string name, TData value);

        ResultInput<TData> Input<TData>(string name, TData value, ICustom custom);

        ResultIO<TData> IO<TData>(string name, TData value);

        ResultIO<TData> IO<TData>(string name, TData value, ICustom custom);

        IObserver<TData> GetObserver<TData>(string name);

        IObservable<TData> GetObservable<TData>(string name);

        void SendMessage<TData>(string name, TData value);
    }
}