using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools
{
	public interface IStatus
	{
		enum LifecycleState
		{
			Unpublished,
			Working,
			Terminated,
			TerminatedUnexpected,
			Quit,
		}

		public LifecycleState Status { get; }
	}
}