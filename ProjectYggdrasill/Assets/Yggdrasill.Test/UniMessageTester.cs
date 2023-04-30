using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using Yggdrasill.Message;

namespace Yggdrasill.Test
{
	public class UniMessageTester : MonoBehaviour
	{
		#region Inspector

		[Header(nameof(UniMessageTester))]
		[SerializeField]
        private string m_Message = default;

        [SerializeField]
        private float m_TimeScale = 1f;

        #endregion Inspector

        private void Update()
        {
            MessageCache.SendMessage(m_Message, Mathf.Sin(Time.time * m_TimeScale * 2 * Mathf.PI));
        }
    }
}
