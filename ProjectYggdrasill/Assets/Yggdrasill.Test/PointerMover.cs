using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Yggdrasill
{
	public class PointerMover : MonoBehaviour
	{
		#region Inspector

		[Header(nameof(PointerMover))]
		[SerializeField]
        private RectTransform m_Red = default;

        [SerializeField]
        private RectTransform m_Green = default;

        [SerializeField]
        private RectTransform m_Blue = default;

        [SerializeField]
        private bool m_ButtonDown = true;

        [SerializeField]
        private bool m_Button = true;

        [SerializeField]
        private bool m_ButtonUp = true;

        #endregion Inspector

        private void Update()
        {
            if (m_ButtonDown && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
            {
                m_Blue.gameObject.SetActive(false);
                m_Red.position = Input.mousePosition;
            }

            if (m_Button && (Input.GetMouseButton(0) || Input.GetMouseButton(1)))
            {
                m_Green.gameObject.SetActive(true);
                m_Green.position = Input.mousePosition;
            }
            else
            {
                m_Green.gameObject.SetActive(false);
            }

            if (m_ButtonUp && (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)))
            {
                m_Blue.gameObject.SetActive(true);
                m_Blue.position = Input.mousePosition;
            }
        }
	}
}
