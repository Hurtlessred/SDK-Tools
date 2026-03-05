using SDKTools.Develop;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SDKTools.Sample
{
    public class UniConsoleSampleSlider : MonoBehaviour, UniConsole.IObserver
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

        public enum EItemType
        {
            Text,
            Slider,
            UIGraph,
        }

        #region UniConsole.IObserver

        void StaticHolder<IUniConsole>.IObserver.InstanceRegistered(IUniConsole console)
        {
            m_Handler.Reset();

            switch (m_ValueType)
            {
                case EValueType.String:
                    RegisterString(console);
                    break;

                case EValueType.Float:
                    RegisterFloat(console);
                    break;

                case EValueType.Int:
                    RegisterInt(console);
                    break;
            }
        }

        void StaticHolder<IUniConsole>.IObserver.InstanceUnregistered(IUniConsole instance)
        {
            m_Handler.DisposeAll();
        }

        #endregion

        #region Inspector

        [Header(nameof(UniConsoleSampleSlider))]
        [SerializeField]
        private string m_MessageName = "message";

        [SerializeField]
        private EDirectionType m_DirectionType = EDirectionType.Output;

        [SerializeField]
        private EValueType m_ValueType = EValueType.String;

        [SerializeField]
        private EItemType m_ItemType = EItemType.Text;

        [SerializeField]
        private Slider m_Slider = default;

        [SerializeField]
        private Color m_ItemColor = Color.gray;

        #endregion Inspector

        private DisposableHandler m_Handler = new DisposableHandler();

        private void Awake()
        {
            var colors = m_Slider.colors;
            colors.normalColor = m_ItemColor;
            colors.disabledColor = m_ItemColor;
            m_Slider.colors = colors;
        }

        private void OnEnable()
        {            
            UniConsole.Observe(this);
        }

        private void OnDisable()
        {
            UniConsole.Unobserve(this);            
        }

        private void RegisterString(IUniConsole console)
        {
            string value = string.Empty;
            Action<string> input = x => m_Slider.value = float.Parse(x);
            Func<string> output = () => m_Slider.value.ToString();

            Register(console, value, input, output);
        }

        private void RegisterFloat(IUniConsole console)
        {
            float value = 0;
            Action<float> input = x => m_Slider.value = x;
            Func<float> output = () => m_Slider.value;

            Register(console, value, input, output);
        }

        private void RegisterInt(IUniConsole console)
        {
            int value = 0;
            Action<int> input = x => m_Slider.value = x;
            Func<int> output = () => (int)m_Slider.value;

            Register(console, value, input, output);
        }

        private void Register<TData>(IUniConsole console, TData value, Action<TData> input, Func<TData> output)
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
                    RegisterInput(console, custom, value, input);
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
                    RegisterOutput(console, custom, value, output);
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
                    RegisterIO(console, custom, value, input, output);
                    break;
            }
        }

        private void RegisterInput<TData>(IUniConsole console, ICustom custom, TData value, Action<TData> input)
        {
            var consoleInput = console.GetInput(m_MessageName, value, custom);

            consoleInput.Item.Color = m_ItemColor;

            m_Slider.interactable = false;

            consoleInput.Read(x => input(x)).AddTo(m_Handler.Disposer);
        }

        private void RegisterOutput<TData>(IUniConsole console, ICustom custom, TData value, Func<TData> output)
        {
            var consoleOutput = console.GetOutput(m_MessageName, value, custom);

            consoleOutput.Item.Color = m_ItemColor;

            m_Slider.interactable = true;

            m_Slider.onValueChanged.Read(x => consoleOutput.Write(output())).AddTo(m_Handler.Disposer);
        }

        private void RegisterIO<TData>(IUniConsole console, ICustom custom, TData value, Action<TData> input, Func<TData> output)
        {
            var consoleIO = console.GetIO(m_MessageName, value, custom);

            consoleIO.Item.Color = m_ItemColor;

            m_Slider.interactable = true;
            
            consoleIO.Read(x => input(x)).AddTo(m_Handler.Disposer);
            m_Slider.onValueChanged.Read(x => consoleIO.Write(output())).AddTo(m_Handler.Disposer);
        }
    }
}
