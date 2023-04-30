using UnityEngine;

namespace Yggdrasill.Draw
{
    public class UniDrawCamera : MonoBehaviour
    {
        private void OnPostRender()
        {
            UniDraw.RenderLine(transform);
            UniDraw.RenderOneStroke(transform);
        }
    }
}