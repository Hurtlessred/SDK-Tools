using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using Yggdrasill.Develop;

namespace Yggdrasill.Sample
{
	public class UniDevelopLogGraph : MonoBehaviour 
	{
        private const string m_LogCallBack = "LogCallBack";
        private const string m_UnitInput = "UnitInput";
        private const string m_DisposeTest = "DisposeTest";
        private const string m_LogHandled = "LogHandled";

        private ResultOutput<bool> m_LogCallBackOutput;
        private ResultOutput<string> m_LogOutput;

        private readonly DisposableHandler m_Handler = new DisposableHandler();

        private void Start()
        {
            UniDevelop.RegisterAction(OnUniDevelopEnabled, OnUniDevelopDisabled).AddTo(this);
        }

        private void OnUniDevelopEnabled(IUniConsole develop)
        {
            m_Handler.Reset();

            develop
                .Input(m_UnitInput, Unit.Default)
                .Subscribe(_ => Debug.LogWarning("Interacted", this))
                .AddTo(m_Handler.Disposer);

            var graph = new UniConsoleCustom.UIGraph(Color.yellow);
            graph.KeepPreValue = false;

            m_LogCallBackOutput = develop.Output(m_LogCallBack, false, graph);

            var disposer = develop.Input(m_DisposeTest, Unit.Default);

            disposer
                .Where(_ => m_LogCallBackOutput.Item != null && disposer.Item != null)
                .Subscribe(_ => { m_LogCallBackOutput.Item.Dispose(); disposer.Item.Dispose(); })
                .AddTo(m_Handler.Disposer);

            m_LogOutput = develop.Output(m_LogHandled, m_LogHandled);

            Application.logMessageReceived += HandleLog;
        }

        private void OnUniDevelopDisabled(IUniConsole deveolp)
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

        private int m_Count = 0;

        private void HandleLog(string logString, string stackTrace, LogType type)
        {
            if (type == LogType.Warning || type == LogType.Error || type == LogType.Exception)
            {
                m_LogCallBackOutput.Send(true);
            }

            m_LogOutput.Send($"{m_Count++} : {logString}");
        }
    }
}
