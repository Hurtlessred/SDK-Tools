using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill.Develop
{
    public interface ICustom { }

    public static partial class UniConsoleCustom
    {
        public interface IText : ICustom { }

        public class Text : IText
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

        public class UIGraph : IUIGraph
        {
            public static IUIGraph Default { get; } = new UIGraph(Color.green);

            public const float MinItemHeight = 50f;

            public Color PointColor { get; set; }

            public float ItemHeight { get; set; }

            public Color LineColor { get; set; } = Color.gray;
            public Color BackColor { get; set; } = Color.black;

            public float ValueRange { get; set; } = 1.0f;

            public bool ValuePerFrame { get; set; } = true;
            public bool KeepPreValue { get; set; } = true;

            public UIGraph(Color point)
            {
                PointColor = point;
                ItemHeight = MinItemHeight;
            }

            public UIGraph(Color point, float height)
            {
                PointColor = point;
                ItemHeight = height;
            }
        }

        public interface ISlider : ICustom
        {
            float MinValue { get; }
            float MaxValue { get; }
        }

        public class Slider : ISlider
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

        public interface IInputField : ICustom { }

        public class InputField : IInputField
        {
            public static IInputField Default { get; } = new InputField();
        }

        public interface IButton : ICustom { }

        public class Button : IButton
        {
            public static IButton Default { get; } = new Button();
        }

        public interface IColorSlider : ICustom { }

        public class ColorSlider : IColorSlider
        {
            public static IColorSlider Default { get; } = new ColorSlider();
        }
    }
}