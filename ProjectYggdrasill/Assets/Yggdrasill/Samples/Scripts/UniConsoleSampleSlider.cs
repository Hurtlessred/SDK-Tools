using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Yggdrasill.Develop;
using Yggdrasill.Extensions;

namespace Yggdrasill.Sample
{
    public class UniConsoleSampleSlider : MonoBehaviour 
    {
        private enum EDirectionType
        {
            Input,
            Output,
            IO,
        }

        private enum EValueType
        {
            String,
            Float,
            Int,
        }

        [Serializable]
        private class ValueTypeReactiveProperty : ReactiveProperty<EValueType> { }

#if UNITY_EDITOR
        [UnityEditor.CustomPropertyDrawer(typeof(ValueTypeReactiveProperty))]
        private class ExtendInspectorDisplayDrawer : InspectorDisplayDrawer { }
#endif

        public enum EItemType
        {
            Text,
            Slider,
            UIGraph,
        }

        #region Inspector

        [Header(nameof(UniConsoleSampleSlider))]
        [SerializeField]
        private StringReactiveProperty m_MessageNameProperty = new StringReactiveProperty("message");

        [SerializeField]
        private EDirectionType m_DirectionType = EDirectionType.Output;

        [SerializeField]
        private ValueTypeReactiveProperty m_ValueType = new ValueTypeReactiveProperty();

        [SerializeField, FormerlySerializedAs("m_OutputType")]
        private EItemType m_ItemType = EItemType.Text;

        [SerializeField]
        private Slider m_Slider = default;

        [SerializeField]
        private Color m_ItemColor = Color.gray;

        #endregion Inspector

        private void Start()
        {
            var colors = m_Slider.colors;
            colors.normalColor = m_ItemColor;
            colors.disabledColor = m_ItemColor;
            m_Slider.colors = colors;

            RegisterItem();
        }

        private void RegisterItem()
        {
            switch (m_ValueType.Value)
            {
                case EValueType.String:
                    RegisterString();
                    break;

                case EValueType.Float:
                    RegisterFloat();
                    break;

                case EValueType.Int:
                    RegisterInt();
                    break;
            }
        }

        private void RegisterString()
        {
            string value = string.Empty;
            Action<string> input = x => m_Slider.value = float.Parse(x);
            Func<string> output = () => m_Slider.value.ToString();

            Register(value, input, output);
        }

        private void RegisterFloat()
        {
            float value = 0;
            Action<float> input = x => m_Slider.value = x;
            Func<float> output = () => m_Slider.value;

            Register(value, input, output);
        }

        private void RegisterInt()
        {
            int value = 0;
            Action<int> input = x => m_Slider.value = x;
            Func<int> output = () => (int)m_Slider.value;

            Register(value, input, output);
        }

        private void Register<TData>(TData value, Action<TData> input, Func<TData> output)
        {
            ICustom custom;

            switch (m_DirectionType)
            {
                case EDirectionType.Input:
                    switch (m_ItemType)
                    {
                        case EItemType.Slider:
                            custom = new UniConsoleCustoms.Slider(m_Slider);
                            break;

                        default:
                            Debug.LogWarning($"Input type not supported : {m_ItemType}", this);
                            return;
                    }
                    RegisterInputAsync(custom, value, input).Forget();
                    break;

                case EDirectionType.Output:
                    switch (m_ItemType)
                    {
                        case EItemType.Text:
                            custom = UniConsoleCustoms.Text.Default;
                            break;

                        case EItemType.UIGraph:
                            custom = UniConsoleCustoms.UIGraph.Default;
                            break;

                        case EItemType.Slider:
                            custom = new UniConsoleCustoms.Slider(m_Slider);
                            break;

                        default:
                            Debug.LogWarning($"Output type not supported : {m_ItemType}", this);
                            return;
                    }
                    RegisterOutputAsync(custom, value, output).Forget();
                    break;

                case EDirectionType.IO:
                    switch (m_ItemType)
                    {
                        case EItemType.Slider:
                            custom = new UniConsoleCustoms.Slider(m_Slider);
                            break;

                        default:
                            Debug.LogWarning($"IO type not supported : {m_ItemType}", this);
                            return;
                    }
                    RegisterIOAsync(custom, value, input, output).Forget();
                    break;
            }
        }

        private async UniTask RegisterInputAsync<TData>(ICustom custom, TData value, Action<TData> input)
        {
            var console = await UniConsole.OnInitialized.WithCancelOnDestroy(this);

            if (!console.IsValid) { return; }

            var result = console.Value.GetInput(m_MessageNameProperty.Value, value, custom);

            result.Item.Color = m_ItemColor;

            m_Slider.interactable = false;
            result.Subscribe(x => input(x)).AddTo(this);
        }

        private async UniTask RegisterOutputAsync<TData>(ICustom custom, TData value, Func<TData> output)
        {
            var console = await UniConsole.OnInitialized.WithCancelOnDestroy(this);

            if (!console.IsValid) { return; }

            var result = console.Value.GetOutput(m_MessageNameProperty.Value, value, custom);

            result.Item.Color = m_ItemColor;

            m_Slider.interactable = true;
            m_Slider
                .OnValueChangedAsObservable()
                .Subscribe(x => result.Send(output()))
                .AddTo(this);
        }

        private async UniTask RegisterIOAsync<TData>(ICustom custom, TData value, Action<TData> input, Func<TData> output)
        {
            var console = await UniConsole.OnInitialized.WithCancelOnDestroy(this);

            if (!console.IsValid) { return; }

            var result = console.Value.GetIO(m_MessageNameProperty.Value, value, custom);

            result.Item.Color = m_ItemColor;

            m_Slider.interactable = true;
            result.Subscribe(x => input(x)).AddTo(this);
            m_Slider
                .OnValueChangedAsObservable()
                .Subscribe(x => result.Send(output()))
                .AddTo(this);
        }
    }
}
