using System.Collections;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Yggdrasill
{
    public class CanvasShortcut : MonoBehaviour
    {
#region

#pragma warning disable 414
        [SerializeField]
        private KeyCode m_KeyShortCut = KeyCode.Tab;

#if UNITY_INPUT_SYSTEM
        [SerializeField]
        private Key m_KeyShortCutInputSystem = Key.Tab;
#endif
#pragma warning restore 414

        [SerializeField]
        private CanvasContainer m_CanvasContainer = default;

        #endregion

        private void Start()
        {
#if UNITY_INPUT_SYSTEM

            if (Keyboard.current != null)
            {
                this.UpdateAsObservable()
                    .Where(_ => Keyboard.current[m_KeyShortCutInputSystem].wasPressedThisFrame)
                    .Subscribe(_ => m_CanvasContainer.SwitchEnable())
                    .AddTo(this);
            }

#else
            this.UpdateAsObservable()
                .Where(_ => UnityEngine.Input.GetKeyDown(m_KeyShortCut))
                .Subscribe(_ => m_CanvasContainer.SwitchEnable())
                .AddTo(this);
#endif
        }
    }
}