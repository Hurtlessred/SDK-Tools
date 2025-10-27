using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SDKTools
{
    public class CanvasShortcut : MonoBehaviour
    {
#region
        [SerializeField]
        private CanvasContainer m_CanvasContainer = default;

#pragma warning disable 414
#if UNITY_INPUT_SYSTEM
        [SerializeField]
        private InputAction m_InputAction = new InputAction("Switch", InputActionType.Button, "<Keyboard>/tab") ;
#else
        [SerializeField]
        private KeyCode m_KeyShortCut = KeyCode.Tab;
#endif
#pragma warning restore 414
        #endregion

        private void Start()
        {
#if UNITY_INPUT_SYSTEM
            m_InputAction.Enable();

            m_InputAction.performed += OnPerformed;
#endif
        }

#if !UNITY_INPUT_SYSTEM
        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(m_KeyShortCut))
            {
                m_CanvasContainer.SwitchEnable();
            }
        }
#endif

        private void OnPerformed(InputAction.CallbackContext callback)
        {
            m_CanvasContainer.SwitchEnable();
        }
    }
}