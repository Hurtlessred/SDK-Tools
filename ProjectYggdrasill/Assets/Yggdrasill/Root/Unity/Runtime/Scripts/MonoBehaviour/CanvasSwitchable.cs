using Cysharp.Threading.Tasks;
using System;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yggdrasill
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
                _ButtonSwitch.OnClickAsObservable()
                    .Subscribe(_ => SwitchEnable())
                    .AddTo(this);
            }

            if (_ButtonClose != null)
            {
                _ButtonClose.OnClickAsObservable()
                    .Subscribe(_ => SetEnable(false))
                    .AddTo(this);
            }
        }
    }
}