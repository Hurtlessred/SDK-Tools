using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using SDKTools.Develop;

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
				.Subscribe(_ => Debug.LogWarning("Interacted", this))
				.AddTo(m_Handler.Disposer);

			var graph = new UniConsoleCustoms.UIGraph(Color.yellow);
			graph.KeepPreValue = false;

			m_LogCallBackOutput = console.GetOutput(m_LogCallBack, false, graph);

			var disposer = console.GetInput(m_DisposeTest, Unit.Default);

			disposer
				.Where(_ => m_LogCallBackOutput.Item != null && disposer.Item != null)
				.Subscribe(_ => { m_LogCallBackOutput.Item.Dispose(); disposer.Item.Dispose(); })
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

        private ResultOutput<bool> m_LogCallBackOutput;
        private ResultOutput<string> m_LogOutput;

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
