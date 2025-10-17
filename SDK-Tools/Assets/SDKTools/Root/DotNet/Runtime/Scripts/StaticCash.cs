using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools
{
	public static class BrakableCash
	{
		private static HashSet<IBrakable> m_Brakables = new HashSet<IBrakable>();

		public static IReadOnlyCollection<IBrakable> Brakables => m_Brakables;

		public static void Add(IBrakable brakable)
		{
			m_Brakables.Add(brakable);
		}

		public static void Remove(IBrakable brakable)
		{
			if (m_Brakables.Contains(brakable))
			{
				m_Brakables.Remove(brakable);
			}
		}

		public static void Clear()
		{
			m_Brakables.Clear();
		}
	}

	public class DisposableHandlerCach
	{
		private static HashSet<CompositeDisposableHandler> m_Handlers = new HashSet<CompositeDisposableHandler>();

		public static IReadOnlyCollection<CompositeDisposableHandler> Handlers => m_Handlers;

		public static void Add(CompositeDisposableHandler handler)
		{
			m_Handlers.Add(handler);
		}

		public static void Remove(CompositeDisposableHandler handler)
		{
			if (m_Handlers.Contains(handler))
			{
				m_Handlers.Remove(handler);
			}
		}

		//[UnityEditor.MenuItem("SDKTools/Editor/DisposableHandlerCach/Clear")]
		public static void Clear()
		{
			m_Handlers.Clear();
		}

		//[UnityEditor.MenuItem("SDKTools/Editor/DisposableHandlerCach/Check")]
		public static void Check()
		{
			//UnityEngine.Debug.Log($"Handlers count : {m_Handlers.Count} / Not disposed : {m_Handlers.Where(x => !x.Disposed).Count()}");
		}
	}

	public static class DisposableCash
	{
		private static HashSet<IDisposableEx> m_Disposables = new HashSet<IDisposableEx>();

		public static IReadOnlyCollection<IDisposableEx> Disposables => m_Disposables;

		public static void Add(IDisposableEx disposable)
		{
			m_Disposables.Add(disposable);
		}

		public static void Remove(IDisposableEx disposable)
		{
			if (m_Disposables.Contains(disposable))
			{
				m_Disposables.Remove(disposable);
			}
		}

		public static void Clear()
		{
			m_Disposables.Clear();
		}
	}
}
