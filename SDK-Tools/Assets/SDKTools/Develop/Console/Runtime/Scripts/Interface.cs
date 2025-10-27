using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Develop
{
	public interface IUniConsole
	{
        ConsoleOutput<TData> GetOutput<TData>(string name, TData initial);
        ConsoleOutput<TData> GetOutput<TData>(string name, TData initial, ICustom custom);

        ConsoleInput<TData> GetInput<TData>(string name, TData initial);
        ConsoleInput<TData> GetInput<TData>(string name, TData initial, ICustom custom);

        ConsoleIO<TData> GetIO<TData>(string name, TData initial);
        ConsoleIO<TData> GetIO<TData>(string name, TData initial, ICustom custom);

        IEventReader<TData> GetEventReader<TData>(string name);
        IEventWriter<TData> GetEventWriter<TData>(string name);

        void SendMessage<TData>(string name, TData initial);

		bool RequestRegister(string name, IUniConsoleItem item);
		bool RequestUnregister(string name, IUniConsoleItem item);
	}

    public interface IUniConsoleItem : IDisposable
	{
        Color Color { get; set; }

		void OnRegistered(string name, IUniConsole console);
		void OnUnregistered(string name, IUniConsole console);
	}
}
