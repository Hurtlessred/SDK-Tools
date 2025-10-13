using SDKTools.Develop;
using SDKTools.Extensions;
using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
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

		#region UniConsole.IObserver

		void StaticHolder<IUniConsole>.IObserver.InstanceRegistered(IUniConsole console)
		{
			RegisterItem(console);
		}

		void StaticHolder<IUniConsole>.IObserver.InstanceUnregistered(IUniConsole instance)
		{

		}

		#endregion

		#region Inspector

		[Header(nameof(UniConsoleSampleSlider))]
        [SerializeField]
        private StringReactiveProperty m_MessageNameProperty = new StringReactiveProperty("message");

        [SerializeField]
        private EDirectionType m_DirectionType = EDirectionType.Output;

        [SerializeField]
        private ValueTypeReactiveProperty m_ValueType = new ValueTypeReactiveProperty();

        [SerializeField]
        private EItemType m_ItemType = EItemType.Text;

        [SerializeField]
        private Slider m_Slider = default;

        [SerializeField]
        private Color m_ItemColor = Color.gray;

		#endregion Inspector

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

        private void RegisterItem(IUniConsole console)
        {
            switch (m_ValueType.Value)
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
                    RegisterInputAsync(console, custom, value, input);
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
                    RegisterOutputAsync(console, custom, value, output);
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
                    RegisterIOAsync(console, custom, value, input, output);
                    break;
            }
        }

        private void RegisterInputAsync<TData>(IUniConsole console, ICustom custom, TData value, Action<TData> input)
        {
            var result = console.GetInput(m_MessageNameProperty.Value, value, custom);

            result.Item.Color = m_ItemColor;

            m_Slider.interactable = false;
            result.Subscribe(x => input(x)).AddTo(this);
        }

        private void RegisterOutputAsync<TData>(IUniConsole console, ICustom custom, TData value, Func<TData> output)
        {
            var result = console.GetOutput(m_MessageNameProperty.Value, value, custom);

            result.Item.Color = m_ItemColor;

            m_Slider.interactable = true;
            m_Slider
                .OnValueChangedAsObservable()
                .Subscribe(x => result.Send(output()))
                .AddTo(this);
        }

        private void RegisterIOAsync<TData>(IUniConsole console, ICustom custom, TData value, Action<TData> input, Func<TData> output)
        {
            var result = console.GetIO(m_MessageNameProperty.Value, value, custom);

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
