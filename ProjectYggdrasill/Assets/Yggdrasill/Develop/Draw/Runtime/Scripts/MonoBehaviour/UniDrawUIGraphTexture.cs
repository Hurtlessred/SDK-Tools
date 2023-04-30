using UnityEngine;
using UnityEngine.UI;

using Random = UnityEngine.Random;

namespace Yggdrasill.Draw
{
    public class UniDrawUIGraphTexture : MonoBehaviour
    {
        #region Inspector

        [Header(nameof(UniDrawUIGraphTexture))]
        [SerializeField]
        private Texture2D m_Texture = default;

        [SerializeField]
        private int m_Width = 256;

        [SerializeField]
        private int m_Height = 256;

        #endregion Inspector

        private DrawTexture2D m_Draw = default;

        private void Awake()
        {
            if (m_Texture == null)
            {
                m_Texture = new Texture2D(m_Width, m_Height);
                m_Texture.name = "Graph";
            }

            m_Draw = new DrawTexture2D();

            var image = GetComponent<RawImage>();

            image.texture = m_Texture;
        }

        private void Update()
        {
            m_Draw.Begin(m_Texture);

            m_Draw.Clear(new Color(0.0f, 0.2f, 0.0f));
            m_Draw.DrawRectangleFill(10, 10, 60, 60, Color.gray);
            m_Draw.DrawRectangle(0, 0, m_Width - 1, m_Height - 1, Color.green);

            for (int i = 0; i < 100; i++)
            {
                Color col = new Color((float)Random.value, (float)Random.value, (float)Random.value);

                int x1 = (int)(Random.value * 255.0f);
                int y1 = (int)(Random.value * 255.0f);
                int x2 = (int)(Random.value * 255.0f);
                int y2 = (int)(Random.value * 255.0f);

                m_Draw.DrawLine(x1, y1, x2, y2, col);
            }

            m_Draw.End();
        }
    }
}