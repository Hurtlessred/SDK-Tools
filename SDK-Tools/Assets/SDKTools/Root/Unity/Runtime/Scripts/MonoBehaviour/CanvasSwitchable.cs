using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SDKTools
{
    public class CanvasSwitchable : CanvasContainer
    {
        #region Inspector

        [SerializeField]
        private Button _ButtonSwitch = default;

        [SerializeField]
        private Button _ButtonClose = default;

        #endregion

        protected override void Start()
        {
            base.Start();

            if (_ButtonSwitch != null)
            {
                _ButtonSwitch.onClick.AddListener(() => SwitchEnable());
            }

            if (_ButtonClose != null)
            {
                _ButtonClose.onClick.AddListener(() => SetEnable(false));
            }
        }
    }
}