using SDKTools.Message;
using System.Collections.Concurrent;
using UnityEngine;

namespace SDKTools.Develop
{
    public sealed class UniConsoleScrollList : MonoBehaviour, IUniConsole
    {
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

        public bool RequestRegister(string name, IUniConsoleItem item)
        {
            if (m_DefaultItems.ContainsKey(name)) { return false; }

            if (m_DefaultItems.TryAdd(name, item))
            {
                item.OnRegistered(name, this);
                return true;
            }
            else
            {
                Debug.LogWarning($"Fail to add item to {nameof(m_DefaultItems)}", this);
                return false;
            }
        }

        public bool RequestUnregister(string name, IUniConsoleItem item)
        {
            if (!m_DefaultItems.ContainsKey(name)) { return false; }

            if (m_DefaultItems[name] != item) { return false; }

            if (m_DefaultItems.TryRemove(name, out var removed))
            {
                removed.OnUnregistered(name, this);
                return true;
            }
            else
            {
                return false;
            }
        }

        private void OnEnable()
        {
            StaticHolder<IUniConsole>.TrySetInstance(this);
        }

        private void OnDisable()
        {
            StaticHolder<IUniConsole>.TryRemoveInstance(this);
        }

        // Output
        public ConsoleOutput<TData> GetOutput<TData>(string name, TData value)
        {
            return RegisterOutputDefault(name, value);
        }

        public ConsoleOutput<TData> GetOutput<TData>(string name, TData value, ICustom custom)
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

        private ConsoleOutput<TData> RegisterOutputDefault<TData>(string name, TData value)
        {
            if (m_DefaultItems.TryGetValue(name, out var output))
            {
                return new ConsoleOutput<TData>(output, GetEventWriter<TData>(name));
            }

            ConsoleOutput<TData> result;

            switch (value)
            {
                case string x:
                    result = RegisterOutputText(name, value, UniConsoleCustoms.Text.Default);
                    break;

                default:
                    result = RegisterOutputText(name, value, UniConsoleCustoms.Text.Default);
                    break;
            }

            RequestRegister(name, result.Item);

            return result;
        }

        private ConsoleOutput<TData> RegisterOutputText<TData>(string name, TData value, UniConsoleCustoms.IText custom)
        {
            var item = Instantiate(m_Text, m_ContentTarget);

            var observer = item.InitializeAsOutput(name, value, custom);

            return new ConsoleOutput<TData>(item, observer);
        }

        private ConsoleOutput<TData> RegisterOutputSlider<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            var item = Instantiate(m_Slider, m_ContentTarget);

            var observer = item.InitializeAsOutput(name, value, custom);

            return new ConsoleOutput<TData>(item, observer);
        }

        private ConsoleOutput<TData> RegisterOutputUIGraph<TData>(string name, TData value, UniConsoleCustoms.IUIGraph custom)
        {
            var item = Instantiate(m_UIGraph, m_ContentTarget);

            var observer = item.InitializeAsOutput(name, value, custom);

            return new ConsoleOutput<TData>(item, observer);
        }

        // Input
        public ConsoleInput<TData> GetInput<TData>(string name, TData value)
        {
            return RegisterInputDefault(name, value);
        }

        public ConsoleInput<TData> GetInput<TData>(string name, TData value, ICustom custom)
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

        private ConsoleInput<TData> RegisterInputDefault<TData>(string name, TData value)
        {
            if (m_DefaultItems.TryGetValue(name, out var input))
            {
                return new ConsoleInput<TData>(input, GetEventReader<TData>(name));
            }

            ConsoleInput<TData> result;

            // [Todo] Correspond to more data type variation
            switch (value)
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

            RequestRegister(name, result.Item);

            return result;
        }

        private ConsoleInput<TData> RegisterInputInputField<TData>(string name, TData value, UniConsoleCustoms.IInputField custom)
        {
            var item = Instantiate(m_InputField, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ConsoleInput<TData>(item, observable);
        }

        private ConsoleInput<TData> RegisterInputButton<TData>(string name, TData value, UniConsoleCustoms.IButton custom)
        {
            var item = Instantiate(m_Button, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ConsoleInput<TData>(item, observable);
        }

        private ConsoleInput<TData> RegisterInputSlider<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            var item = Instantiate(m_Slider, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ConsoleInput<TData>(item, observable);
        }

        private ConsoleInput<TData> RegisterInputColorSlider<TData>(string name, TData value, UniConsoleCustoms.IColorSlider custom)
        {
            var item = Instantiate(m_ColorSlider, m_ContentTarget);

            var observable = item.InitializeAsInput(name, value, custom);

            return new ConsoleInput<TData>(item, observable);
        }

        // IO
        public ConsoleIO<TData> GetIO<TData>(string name, TData value)
        {
            return RegisterIODefault(name, value);
        }

        public ConsoleIO<TData> GetIO<TData>(string name, TData value, ICustom custom)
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

        private ConsoleIO<TData> RegisterIODefault<TData>(string name, TData value)
        {
            if (m_DefaultItems.TryGetValue(name, out var item))
            {
                return new ConsoleIO<TData>(item, GetEventReader<TData>(name), GetEventWriter<TData>(name));
            }

            ConsoleIO<TData> result;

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

            RequestRegister(name, result.Item);

            return result;
        }

        private ConsoleIO<TData> RegisterIOInputField<TData>(string name, TData value, UniConsoleCustoms.IInputField custom)
        {
            var item = Instantiate(m_InputField, m_ContentTarget);

            var (observable, observer) = item.InitializeAsIO(name, value, custom);

            return new ConsoleIO<TData>(item, observable, observer);
        }

        private ConsoleIO<TData> RegisterIOSlider<TData>(string name, TData value, UniConsoleCustoms.ISlider custom)
        {
            var item = Instantiate(m_Slider, m_ContentTarget);

            var (observable, observer) = item.InitializeAsIO(name, value, custom);

            return new ConsoleIO<TData>(item, observable, observer);
        }

        private ConsoleIO<TData> RegisterIOButton<TData>(string name, TData value, UniConsoleCustoms.IButton custom)
        {
            var item = Instantiate(m_Button, m_ContentTarget);

            var (observable, observer) = item.InitializeAsIO(name, value, custom);

            return new ConsoleIO<TData>(item, observable, observer);
        }

        public IEventReader<TData> GetEventReader<TData>(string name)
        {
            return MessageCache.GetEventReader<TData>(name);
        }

        public IEventWriter<TData> GetEventWriter<TData>(string name)
        {
            return MessageCache.GetEventWriter<TData>(name);
        }

        public void SendMessage<TData>(string name, TData value)
        {
            MessageCache.SendMessage(name, value);
        }
    }
}