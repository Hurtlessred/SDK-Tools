using UnityEngine;

namespace Yggdrasill.Extensions
{
    public static class CameraExtention
    {
        public static void SetRect(this Camera camera, RectTransform rectScreen, RectTransform rectTarget)
        {
            var screen = rectScreen.ToScreenSpace();
            var target = rectTarget.ToScreenSpace();

            var result = new Rect();

            result.xMin = target.xMin / screen.width;
            result.xMax = target.xMax / screen.width;
            result.yMin = target.yMin / screen.height;
            result.yMax = target.yMax / screen.height;

            camera.rect = result;
        }
    }
}