using Cysharp.Threading.Tasks;
using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Yggdrasill.Develop;
using Yggdrasill.Extensions;

namespace Yggdrasill.Sample
{
    public class UniDevelopSampleText : MonoBehaviour
    {
        private enum EValueType
        {
            String,
            Float,
            Int,
            Color,
            Unit,
        }

        [Serializable]
        private class ValueTypeReactiveProperty : ReactiveProperty<EValueType> { }

#if UNITY_EDITOR

        [UnityEditor.CustomPropertyDrawer(typeof(ValueTypeReactiveProperty))]
        private class ExtendInspectorDisplayDrawer : InspectorDisplayDrawer { }

#endif

        public enum EItemType
        {
            InputField,
            Button,
            Slider,
            ColorSlider,
        }

        #region Inspector

        [Header(nameof(UniDevelopSampleText))]
        [SerializeField]
        private StringReactiveProperty m_MessageNameProperty = new StringReactiveProperty("message");

        [SerializeField]
        private ValueTypeReactiveProperty m_ValueType = new ValueTypeReactiveProperty();

        [SerializeField]
        private EItemType m_InputType = EItemType.InputField;

        [SerializeField]
        private Text m_Text = default;

        [SerializeField]
        private Color m_ItemColor = Color.gray;

        #endregion Inspector

        private int m_Count = 0;

        private void Start()
        {
            m_Text.color = m_ItemColor;

            RegisterAsync().Forget();
        }

        private async UniTask RegisterAsync()
        {
            var develop = await UniDevelop.OnInitialized.WithCancelOnDestroy(this);

            if (!develop.IsValid) { return; }

            ICustom custom;

            switch (m_InputType)
            {
                case EItemType.InputField:
                    custom = UniConsoleCustom.InputField.Default;
                    break;

                case EItemType.Button:
                    custom = UniConsoleCustom.Button.Default;
                    break;

                case EItemType.Slider:
                    custom = UniConsoleCustom.Slider.Default;
                    break;

                case EItemType.ColorSlider:
                    custom = UniConsoleCustom.ColorSlider.Default;
                    break;

                default:
                    Debug.LogWarning($"Input type not supported : {m_InputType}", this);
                    return;
            }

            switch (m_ValueType.Value)
            {
                case EValueType.String:
                    {
                        var result = develop.Value.Input(m_MessageNameProperty.Value, string.Empty, custom);

                        result.Item.Color = m_ItemColor;
                        result.SubscribeToText(m_Text)
                            .AddTo(m_Text);
                    }
                    break;

                case EValueType.Float:
                    {
                        var result = develop.Value.Input(m_MessageNameProperty.Value, 0f, custom);

                        result.Item.Color = m_ItemColor;
                        result.SubscribeToText(m_Text)
                            .AddTo(m_Text);
                    }
                    break;

                case EValueType.Int:
                    {
                        var result = develop.Value.Input(m_MessageNameProperty.Value, 0, custom);

                        result.Item.Color = m_ItemColor;
                        result.SubscribeToText(m_Text)
                            .AddTo(m_Text);
                    }
                    break;

                case EValueType.Color:
                    {
                        var result = develop.Value.Input(m_MessageNameProperty.Value, Color.red, custom);

                        result.Item.Color = m_ItemColor;
                        result.SubscribeToText(m_Text)
                            .AddTo(m_Text);
                    }
                    break;

                case EValueType.Unit:
                    {
                        var result = develop.Value.Input(m_MessageNameProperty.Value, Unit.Default, custom);

                        result.Item.Color = m_ItemColor;
                        result.Select(_ => $"Count : {++m_Count}")
                            .SubscribeToText(m_Text)
                            .AddTo(m_Text);
                    }
                    break;
            }
        }
    }
}