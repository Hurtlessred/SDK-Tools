using UnityEngine;

namespace SDKTools.Develop
{
    public interface ICustom
    { }

    public static partial class UniConsoleCustoms
    {
        public interface IText : ICustom
        { }

        public struct Text : IText
        {
            public static IText Default { get; } = new Text();
        }

        public interface IUIGraph : ICustom
        {
            Color PointColor { get; }

            float ItemHeight { get; }

            Color LineColor { get; }
            Color BackColor { get; }

            float ValueRange { get; }

            bool ValuePerFrame { get; }
            bool KeepPreValue { get; }
        }

        public struct UIGraph : IUIGraph
        {
            public static IUIGraph Default { get; } = new UIGraph(Color.green);

            public const float MinItemHeight = 50f;

            public Color PointColor { get; set; }

            public float ItemHeight { get; set; }

            public Color LineColor { get; set; }
            public Color BackColor { get; set; }

            public float ValueRange { get; set; }

            public bool ValuePerFrame { get; set; }
            public bool KeepPreValue { get; set; }

            public UIGraph(Color point)
            {
                PointColor = point;
                ItemHeight = MinItemHeight;

                LineColor = Color.gray;
                BackColor = Color.black;

                ValueRange = 1.0f;

                ValuePerFrame = true;
                KeepPreValue = true;
            }

            public UIGraph(Color point, float height)
            {
                PointColor = point;
                ItemHeight = height;

                LineColor = Color.gray;
                BackColor = Color.black;

                ValueRange = 1.0f;

                ValuePerFrame = true;
                KeepPreValue = true;
            }
        }

        public interface ISlider : ICustom
        {
            float MinValue { get; }
            float MaxValue { get; }
        }

        public struct Slider : ISlider
        {
            public static ISlider Default { get; } = new Slider(0f, 1f);

            public float MinValue { get; set; }
            public float MaxValue { get; set; }

            public Slider(float min, float max)
            {
                MinValue = min;
                MaxValue = max;
            }

            public Slider(UnityEngine.UI.Slider slider)
            {
                MinValue = slider.minValue;
                MaxValue = slider.maxValue;
            }
        }

        public interface IInputField : ICustom
        { }

        public struct InputField : IInputField
        {
            public static IInputField Default { get; } = new InputField();
        }

        public interface IButton : ICustom
        { }

        public struct Button : IButton
        {
            public static IButton Default { get; } = new Button();
        }

        public interface IColorSlider : ICustom
        { }

        public struct ColorSlider : IColorSlider
        {
            public static IColorSlider Default { get; } = new ColorSlider();
        }
    }
}