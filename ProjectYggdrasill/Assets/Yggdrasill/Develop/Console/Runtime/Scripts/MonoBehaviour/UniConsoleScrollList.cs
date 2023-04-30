using Cysharp.Threading.Tasks;
using System;
using System.Collections.Concurrent;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using Yggdrasill.Message;

namespace Yggdrasill.Develop
{
    public sealed class UniConsoleScrollList : AccessibleMonoBehaviour<IUniConsole>, IUniConsole
    {
        public override void OnBrake() { }

        #region Inspector

        [Header(nameof(UniConsoleScrollList))]
        [SerializeField]
        private RectTransform m_ContentTarget = default;

        // Output
        [SerializeField]
        private UniConsoleUIText m_Text = default;

        [SerializeField]
        private UniConsoleUIGraph m_UIGraph = default;

        // IO
        [SerializeField]
        private UniConsoleUIInputField m_InputField = default;

        [SerializeField]
        private UniConsoleUIButton m_Button = default;

        [SerializeField]
        private UniConsoleUISlider m_Slider = default;

        [SerializeField]
        private UniConsoleUIColorSlider m_ColorSlider = default;

        #endregion Inspector

        private ConcurrentDictionary<string, IUniConsoleItem> m_DefaultItems = new ConcurrentDictionary<string, IUniConsoleItem>();

        private void Start()
        {
            SetInstance(this);
        }

        private void OnDestroy()
        {
            RemoveInstance(this);
        }

        private void AddDefaultItem(string name, IUniConsoleItem item)
        {
            if (!m_DefaultItems.ContainsKey(name))
            {
                if (m_DefaultItems.TryAdd(name, item))
                {
                    item.OnDisposing.ToObservable().Subscribe(_ => RemoveDefaultItem(name));
                }
                else
                {
                    Debug.LogWarning($"Fail to add item to {nameof(m_DefaultItems)}", this);
                }
            }
        }

        private void RemoveDefaultItem(string name)
        {
            // UnityEngine.Debug.LogWarning("UniConsoleScrollList.RemoveDefaultItem", this);

            m_DefaultItems.TryRemove(name, out var removed);
        }

        // Output
        public ResultOutput<TData> GetOutput<TData>(string name, TData value)
        {
            return RegisterOutputDefault(name, value);
        }

        public ResultOutput<TData> GetOutput<TData>(string name, TData value, ICustom custom)
        {
            switch (custom)
            {
                case UniConsoleCustoms.IText text:
                    return RegisterOutputText(name, value, text);

                case UniConsoleCustoms.ISlider slider:
                    return RegisterOutputSlider(name, value, slider);

                case UniConsoleCustoms.IUIGraph uiGraph:
                    return RegisterOutputUIGraph(name, value, uiGraph);

                default:
                    Debug.LogWarning($"Corresponded custom item not found. It registered to default output", this);
                    return RegisterOutputDefault(name, value);
            }
        }

        private ResultOutput<TData> RegisterOutputDefault<TData>(string name, TData value)
        {
            if (m_DefaultItems.TryGetValue(name, out var output))
            {
                if (output.Disposed)
                {
                    m_DefaultItems.TryRemove(name, out var _);
                }
                else
                {
                    return new ResultOutput<TData>(output, GetObserver<TData>(name));
                }
            }

            ResultOutput<TData> result;

            switch(value)
            {
                case string x:
                    result = RegisterOutputText(name, value, UniConsoleCustoms.Text.Default);
                    break;

                default:
                    result = RegisterOutputText(name, value, UniConsoleCustoms.Text.Default);
                    break;
            }

            AddDefaultItem(name, result.Item);

            return result;
        }

        private ResultOutput<TData> RegisterOutputText<TData>(string name, TData value, UniConsoleCustoms.IText custom)
        {
            var item = Instantiate(m_Text, m_ContentTarget);

            var observer = item.InitializeAsOutput(name, value, custom);

            return new ResultOutput<TData>(item, observer);
        }

        private ResultOutput<TData> RegisterOutputSlider<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            var item = Instantiate(m_Slider, m_ContentTarget);

            var observer = item.InitializeAsOutput(name, value, custom);

            return new ResultOutput<TData>(item, observer);
        }

        private ResultOutput<TData> RegisterOutputUIGraph<TData>(string name, TData value, UniConsoleCustoms.IUIGraph custom)
        {
            var item = Instantiate(m_UIGraph, m_ContentTarget);

            var observer = item.InitializeAsOutput(name, value, custom);

            return new ResultOutput<TData>(item, observer);
        }

        // Input
        public ResultInput<TData> GetInput<TData>(string name, TData value)
        {
            return RegisterInputDefault(name, value);
        }

        public ResultInput<TData> GetInput<TData>(string name, TData value, ICustom custom)
        {
            switch (custom)
            {
                case UniConsoleCustoms.IInputField field:
                    return RegisterInputInputField(name, value, field);

                case UniConsoleCustoms.IButton button:
                    return RegisterInputButton(name, value, button);

                case UniConsoleCustoms.ISlider slider:
                    return RegisterInputSlider(name, value, slider);

                case UniConsoleCustoms.IColorSlider slider:
                    return RegisterInputColorSlider(name, value, slider);

                default:
                    Debug.LogWarning($"Corresponded custom item not found. It registered to default input", this);
                    return RegisterInputDefault(name, value);
            }
        }

        private ResultInput<TData> RegisterInputDefault<TData>(string name, TData value)
        {
            if (m_DefaultItems.TryGetValue(name, out var input))
            {
                if (input.Disposed)
                {
                    m_DefaultItems.TryRemove(name, out var _);
                }
                else
                {
                    return new ResultInput<TData>(input, GetObservable<TData>(name));
                }
            }

            ResultInput<TData> result;

            // [Todo] Correspond to more data type variation
            switch(value)
            {
                case string x:
                    result = RegisterInputInputField(name, value, new UniConsoleCustoms.InputField());
                    break;

                case Unit x:
                    result = RegisterInputButton(name, value, new UniConsoleCustoms.Button());
                    break;

                default:
                    result = RegisterInputInputField(name, value, new UniConsoleCustoms.InputField());
                    break;
            }

            AddDefaultItem(name, result.Item);

            return result;
        }

        private ResultInput<TData> RegisterInputInputField<TData>(string name, TData value, UniConsoleCustoms.IInputField custom)
        {
            var item = Instantiate(m_InputField, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ResultInput<TData>(item, observable);
        }

        private ResultInput<TData> RegisterInputButton<TData>(string name, TData value, UniConsoleCustoms.IButton custom)
        {
            var item = Instantiate(m_Button, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ResultInput<TData>(item, observable);
        }

        private ResultInput<TData> RegisterInputSlider<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            var item = Instantiate(m_Slider, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ResultInput<TData>(item, observable);
        }

        private ResultInput<TData> RegisterInputColorSlider<TData>(string name, TData value, UniConsoleCustoms.IColorSlider custom)
        {
            var item = Instantiate(m_ColorSlider, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ResultInput<TData>(item, observable);
        }

        // IO
        public ResultIO<TData> GetIO<TData>(string name, TData value)
        {
            return RegisterIODefault(name, value);
        }

        public ResultIO<TData> GetIO<TData>(string name, TData value, ICustom custom)
        {
            switch (custom)
            {
                case UniConsoleCustoms.IInputField input:
                    return RegisterIOInputField(name, value, input);

                case UniConsoleCustoms.IButton button:
                    return RegisterIOButton(name, value, button);

                case UniConsoleCustoms.ISlider slider:
                    return RegisterIOSlider(name, value, slider);

                default:
                    Debug.LogWarning($"Corresponded custom item not found. It registered to default input", this);
                    return RegisterIODefault(name, value);
            }
        }

        private ResultIO<TData> RegisterIODefault<TData>(string name, TData value)
        {
            if (m_DefaultItems.TryGetValue(name, out var item))
            {
                if (item.Disposed)
                {
                    m_DefaultItems.TryRemove(name, out var _);
                }
                else
                {
                    return new ResultIO<TData>(item, GetObservable<TData>(name), GetObserver<TData>(name));
                }
            }

            ResultIO<TData> result;

            // [Todo] Correspond to more data type variation
            switch (value)
            {
                case string x:
                    result = RegisterIOInputField(name, value, UniConsoleCustoms.InputField.Default);
                    break;

                case float x:
                    result = RegisterIOSlider(name, value, UniConsoleCustoms.Slider.Default);
                    break;

                default:
                    result = RegisterIOInputField(name, value, UniConsoleCustoms.InputField.Default);
                    break;
            }

            AddDefaultItem(name, result.Item);

            return result;
        }

        private ResultIO<TData> RegisterIOInputField<TData>(string name, TData value, UniConsoleCustoms.IInputField custom)
        {
            var item = Instantiate(m_InputField, m_ContentTarget);

            var (observable, observer) = item.InitializeAsIO(name, value, custom);

            return new ResultIO<TData>(item, observable, observer);
        }

        private ResultIO<TData> RegisterIOSlider<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            var item = Instantiate(m_Slider, m_ContentTarget);

            var (observable, observer) = item.InitializeAsIO(name, value, custom);

            return new ResultIO<TData>(item, observable, observer);
        }

        private ResultIO<TData> RegisterIOButton<TData>(string name, TData value, UniConsoleCustoms.IButton custom)
        {
            var item = Instantiate(m_Button, m_ContentTarget);

            var (observable, observer) = item.InitializeAsIO(name, value, custom);

            return new ResultIO<TData>(item, observable, observer);
        }

        public IObservable<TData> GetObservable<TData>(string name)
        {
            return MessageCache.GetObservable<TData>(name);
        }

        public IObserver<TData> GetObserver<TData>(string name)
        {
            return MessageCache.GetObserver<TData>(name);
        }

        public void SendMessage<TData>(string name, TData value)
        {
            MessageCache.SendMessage(name, value);
        }
    }
}