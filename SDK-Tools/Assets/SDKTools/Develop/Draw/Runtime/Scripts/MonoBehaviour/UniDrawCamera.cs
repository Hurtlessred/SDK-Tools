using UnityEngine;

namespace SDKTools.Draw
{
    public class UniDrawCamera : MonoBehaviour
    {
        private void OnPostRender()
        {
            UniDraw.RenderLine(transform);
            UniDraw.RenderOneStroke(transform);
            UniDraw.Clear();
        }
    }
}