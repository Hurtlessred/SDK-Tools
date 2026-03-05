using SDKTools.Develop;
using System;
using UnityEngine;
using UnityEngine.UI;


namespace SDKTools.Sample
{
    public class UniConsoleSampleText : MonoBehaviour, UniConsole.IObserver
    {
        private enum EValueType
        {
            String,
            Float,
            Int,
            Color,
            Unit,
        }

        public enum EItemType
        {
            InputField,
            Button,
            Slider,
            ColorSlider,
        }

        #region UniConsole.IObserver

        void StaticHolder<IUniConsole>.IObserver.InstanceRegistered(IUniConsole console)
        {
            m_Handler.Reset();

            ICustom custom;

            switch (m_InputType)
            {
                case EItemType.InputField:
                    custom = UniConsoleCustoms.InputField.Default;
                    break;

                case EItemType.Button:
                    custom = UniConsoleCustoms.Button.Default;
                    break;

                case EItemType.Slider:
                    custom = UniConsoleCustoms.Slider.Default;
                    break;

                case EItemType.ColorSlider:
                    custom = UniConsoleCustoms.ColorSlider.Default;
                    break;

                default:
                    Debug.LogWarning($"Input type not supported : {m_InputType}", this);
                    return;
            }

            switch (m_ValueType)
            {
                case EValueType.String:
                    {
                        var input = console.GetInput(m_MessageName, string.Empty, custom);

                        input.Item.Color = m_ItemColor;
                        input.Read(x => m_Text.text = x).AddTo(m_Handler.Disposer);
                    }
                    break;

                case EValueType.Float:
                    {
                        var input = console.GetInput(m_MessageName, 0f, custom);

                        input.Item.Color = m_ItemColor;
                        input.Read(x => m_Text.text = x.ToString()).AddTo(m_Handler.Disposer);
                    }
                    break;

                case EValueType.Int:
                    {
                        var input = console.GetInput(m_MessageName, 0, custom);

                        input.Item.Color = m_ItemColor;
                        input.Read(x => m_Text.text = x.ToString()).AddTo(m_Handler.Disposer);
                    }
                    break;

                case EValueType.Color:
                    {
                        var input = console.GetInput(m_MessageName, Color.red, custom);

                        input.Item.Color = m_ItemColor;
                        input.Read(x => m_Text.text = x.ToString()).AddTo(m_Handler.Disposer);
                    }
                    break;

                case EValueType.Unit:
                    {
                        var input = console.GetInput(m_MessageName, Unit.Default, custom);

                        input.Item.Color = m_ItemColor;
                        input.Read(_ => m_Text.text = $"Count : {++m_Count}").AddTo(m_Handler.Disposer);
                    }
                    break;
            }
        }

        void StaticHolder<IUniConsole>.IObserver.InstanceUnregistered(IUniConsole instance)
        {
            m_Handler.DisposeAll();
        }

        #endregion

        #region Inspector

        [Header(nameof(UniConsoleSampleText))]
        [SerializeField]
        private string m_MessageName = "message";

        [SerializeField]
        private EValueType m_ValueType = EValueType.String;

        [SerializeField]
        private EItemType m_InputType = EItemType.InputField;

        [SerializeField]
        private Text m_Text = default;

        [SerializeField]
        private Color m_ItemColor = Color.gray;

        #endregion Inspector

        private DisposableHandler m_Handler = new DisposableHandler();

        private int m_Count = 0;

        private void OnEnable()
        {
            UniConsole.Observe(this);
        }

        private void OnDisable()
        {
            UniConsole.Unobserve(this);
        }

        private void Start()
        {
            m_Text.color = m_ItemColor;
        }
    }
}