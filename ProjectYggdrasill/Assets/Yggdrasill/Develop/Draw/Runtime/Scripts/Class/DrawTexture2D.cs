using UnityEngine;

namespace Yggdrasill.Draw
{
    public class DrawTexture2D
    {
        private Texture2D m_Texture;
        private int m_Width, m_Height;
        private Color[] m_LinesColor = null;

        public void Begin(Texture2D tex)
        {
            m_Texture = tex;
            m_Width = m_Texture.width;
            m_Height = m_Texture.height;

            if (m_LinesColor == null || m_LinesColor.Length != m_Width)
            {
                m_LinesColor = null;
                m_LinesColor = new Color[m_Width];
            }
        }

        public void End()
        {
            m_Texture.Apply();
        }

        // 全面を指定色でクリア.
        public void Clear(Color color)
        {
            for (int i = 0; i < m_Width; i++) { m_LinesColor[i] = color; }
            for (int y = 0; y < m_Height; y++) { m_Texture.SetPixels(0, y, m_Width, 1, m_LinesColor); }
        }

        // 指定の位置にピクセル描画.
        public void SetPixel(int x, int y, Color color)
        {
            if (x < 0 || x >= m_Width || y < 0 || y >= m_Height) { return; }
            m_Texture.SetPixel(x, y, color);
        }

        // 水平ラインの描画.
        private void DrawLineH(int x1, int y1, int x2, Color color)
        {
            if (y1 < 0 || y1 >= m_Height) { return; }

            if (x1 > x2)
            {
                int tmp = x1;
                x1 = x2;
                x2 = tmp;
            }

            if (x2 <= 0 || x1 >= m_Width) { return; }

            if (x1 < 0) { x1 = 0; }
            if (x2 >= m_Width) { x2 = m_Width - 1; }
            for (int x = 0; x <= x2 - x1; x++) { m_LinesColor[x] = color; }

            m_Texture.SetPixels(x1, y1, x2 - x1 + 1, 1, m_LinesColor);
        }

        // 垂直ラインの描画.
        private void DrawLineV(int x1, int y1, int y2, Color color)
        {
            if (x1 < 0 || x1 >= m_Width) { return; }

            if (y1 > y2)
            {
                int tmp = y1;
                y1 = y2;
                y2 = tmp;
            }

            if (y2 <= 0 || y1 >= m_Height) { return; }

            if (y1 < 0) { y1 = 0; }
            if (y2 >= m_Height) { y2 = m_Height - 1; }

            for (int y = y1; y <= y2; y++) { m_Texture.SetPixel(x1, y, color); }
        }

        // ラインの描画.
        public void DrawLine(int x1, int y1, int x2, int y2, Color color)
        {
            if (x1 == x2)
            {
                DrawLineV(x1, y1, y2, color);
                return;
            }

            if (y1 == y2)
            {
                DrawLineH(x1, y1, x2, color);
                return;
            }

            // クリッピング.
            if (x1 < 0 && x2 < 0) { return; }
            if (x1 >= m_Width && x2 >= m_Width) { return; }
            if (y1 < 0 && y2 < 0) { return; }
            if (y1 >= m_Height && y2 >= m_Height) { return; }

            // スクリーン左とのクリッピング.
            if (x1 < 0 && x2 >= 0)
            {
                y1 = (y2 - y1) * (0 - x1) / (x2 - x1) + y1;
                x1 = 0;
            }
            else if (x2 < 0 && x1 >= 0)
            {
                y2 = (y2 - y1) * (0 - x1) / (x2 - x1) + y1;
                x2 = 0;
            }

            // スクリーン右とのクリッピング.
            if (x1 >= m_Width && x2 < m_Width)
            {
                y1 = (y2 - y1) * (m_Width - x1) / (x2 - x1) + y1;
                x1 = m_Width - 1;
            }
            else if (x2 >= m_Width && x1 < m_Width)
            {
                y2 = (y2 - y1) * (m_Width - x1) / (x2 - x1) + y1;
                x2 = m_Width - 1;
            }

            // スクリーン上とのクリッピング.
            if (y1 < 0 && y2 >= 0)
            {
                x1 = (x2 - x1) * (0 - y1) / (y2 - y1) + x1;
                y1 = 0;
            }
            else if (y2 < 0 && y1 >= 0)
            {
                x2 = (x2 - x1) * (0 - y1) / (y2 - y1) + x1;
                y2 = 0;
            }

            // スクリーン下とのクリッピング.
            if (y1 >= m_Height && y2 < m_Height)
            {
                x1 = (x2 - x1) * (m_Height - y1) / (y2 - y1) + x1;
                y1 = m_Height - 1;
            }
            else if (y2 >= m_Height && y1 < m_Height)
            {
                x2 = (x2 - x1) * (m_Height - y1) / (y2 - y1) + x1;
                y2 = m_Height - 1;
            }

            if (x1 < 0) x1 = 0;
            if (x2 < 0) x2 = 0;
            if (x1 >= m_Width) x1 = m_Width - 1;
            if (x2 >= m_Width) x2 = m_Width - 1;
            if (y1 < 0) y1 = 0;
            if (y2 < 0) y2 = 0;
            if (y1 >= m_Height) y1 = m_Height - 1;
            if (y2 >= m_Height) y2 = m_Height - 1;

            int a = Mathf.Abs(x2 - x1);
            int b = Mathf.Abs(y2 - y1);
            int dx = 1;
            int dy = 1;
            if (x1 > x2) dx = -1;
            if (y1 > y2) dy = -1;

            int e = 0;

            if (a > b)
            {
                int y = y1;
                for (int x = x1; x != x2; x += dx)
                {
                    e += b;
                    if (e > a)
                    {
                        e -= a;
                        y += dy;
                    }
                    m_Texture.SetPixel(x, y, color);
                }
            }
            else
            {
                int x = x1;
                for (int y = y1; y != y2; y += dy)
                {
                    e += a;
                    if (e > b)
                    {
                        e -= b;
                        x += dx;
                    }
                    m_Texture.SetPixel(x, y, color);
                }
            }

            m_Texture.SetPixel(x2, y2, color);
        }

        // 矩形枠の描画.
        public void DrawRectangle(int x1, int y1, int x2, int y2, Color color)
        {
            DrawLineH(x1, y1, x2, color);
            DrawLineH(x1, y2, x2, color);
            DrawLineV(x1, y1, y2, color);
            DrawLineV(x2, y1, y2, color);
        }

        // 矩形の塗りつぶし描画.
        public void DrawRectangleFill(int x1, int y1, int x2, int y2, Color color)
        {
            if (x1 > x2)
            {
                int tmp = x1;
                x1 = x2;
                x2 = tmp;
            }

            if (y1 > y2)
            {
                int tmp = y1;
                y1 = y2;
                y2 = tmp;
            }

            if (x1 < 0 && x2 < 0) return;
            if (x1 >= m_Width && x2 >= m_Width) return;
            if (y1 < 0 && y2 < 0) return;
            if (y1 >= m_Height && y2 >= m_Height) return;

            if (x1 < 0) x1 = 0;
            if (x2 >= m_Width) x2 = m_Width - 1;
            if (y1 < 0) y1 = 0;
            if (y2 >= m_Height - 1) y2 = m_Height - 1;

            int scanLineSize = x2 - x1 + 1;

            for (int x = 0; x < scanLineSize; x++) { m_LinesColor[x] = color; }
            for (int y = y1; y <= y2; y++) { m_Texture.SetPixels(x1, y, scanLineSize, 1, m_LinesColor); }
        }
    }
}