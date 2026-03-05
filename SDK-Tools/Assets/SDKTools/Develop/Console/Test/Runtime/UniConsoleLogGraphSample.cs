using SDKTools.Develop;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.Sample
{
    public class UniConsoleLogGraphSample : MonoBehaviour, UniConsole.IObserver
    {
        #region UniConsole.IObserver

        void StaticHolder<IUniConsole>.IObserver.InstanceRegistered(IUniConsole console)
        {
            m_Handler.Reset();

            console
                .GetInput(m_UnitInput, Unit.Default)
                .Read(_ => Debug.LogWarning("Interacted", this))
                .AddTo(m_Handler.Disposer);

            var graph = new UniConsoleCustoms.UIGraph(Color.yellow);
            graph.KeepPreValue = false;

            m_LogCallBackOutput = console.GetOutput(m_LogCallBack, false, graph);

            var disposer = console.GetInput(m_DisposeTest, Unit.Default);

            disposer
                .Read(_ => DisposeItem(disposer))
                .AddTo(m_Handler.Disposer);

            m_LogOutput = console.GetOutput(m_LogHandled, m_LogHandled);

            Application.logMessageReceived += HandleLog;
        }

        void StaticHolder<IUniConsole>.IObserver.InstanceUnregistered(IUniConsole console)
        {
            m_Handler.DisposeAll();

            Application.logMessageReceived -= HandleLog;

            if (m_LogCallBackOutput.Item != null)
            {
                m_LogCallBackOutput.Item.Dispose();
            }

            if (m_LogOutput.Item != null)
            {
                m_LogOutput.Item.Dispose();
            }
        }

        #endregion

        private const string m_LogCallBack = "LogCallBack";
        private const string m_UnitInput = "UnitInput";
        private const string m_DisposeTest = "DisposeTest";
        private const string m_LogHandled = "LogHandled";

        private ConsoleOutput<bool> m_LogCallBackOutput;
        private ConsoleOutput<string> m_LogOutput;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        private void OnEnable()
        {
            UniConsole.Observe(this);
        }

        private void OnDisable()
        {
            UniConsole.Unobserve(this);
        }

        private void OnDestroy()
        {
            m_Handler.DisposeAll();

            Application.logMessageReceived -= HandleLog;

            if (m_LogCallBackOutput.Item != null)
            {
                m_LogCallBackOutput.Item.Dispose();
            }

            if (m_LogOutput.Item != null)
            {
                m_LogOutput.Item.Dispose();
            }
        }

        private void DisposeItem(ConsoleInput<Unit> console)
        {
            if (m_LogCallBackOutput.Item != null && console.Item != null)
            {
                m_LogCallBackOutput.Item.Dispose();
                console.Item.Dispose();
            }
        }

        private int m_Count = 0;

        private void HandleLog(string logString, string stackTrace, LogType type)
        {
            if (type == LogType.Warning || type == LogType.Error || type == LogType.Exception)
            {
                m_LogCallBackOutput.Write(true);
            }

            m_LogOutput.Write($"{m_Count++} : {logString}");
        }
    }
}
