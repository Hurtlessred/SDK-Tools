using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

namespace SDKTools.Draw
{
    public static class UniDraw
    {
        #region Static

        public static Material LineMaterial { get; set; }
        public static Color DefaultColor { get; set; } = Color.white;

        private static List<GLLineData> s_Lines = new List<GLLineData>();
        private static List<GLStrokeData> s_Strokes = new List<GLStrokeData>();

        static UniDraw()
        {
            if (LineMaterial == null)
            {
                Shader shader = Shader.Find("Hidden/Internal-Colored");

                LineMaterial = new Material(shader);

                // Unityの単純な着色描画に便利な組み込みシェーダーを使用する
                LineMaterial.hideFlags = HideFlags.HideAndDontSave;

                // アルファブレンディングを有効にする
                LineMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                LineMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

                // 裏面カリングを無効にする
                LineMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);

                // デプス書き込みを無効にする
                LineMaterial.SetInt("_ZWrite", 0);
            }

            Application.quitting += OnApplicationQuit;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnApplicationQuit()
        {
            Application.quitting -= OnApplicationQuit;
        }

        public static void RenderLine(Transform transform)
        {
            if (LineMaterial == null) { return; }

            LineMaterial.SetPass(0);

            GL.PushMatrix();

            // 描画用の変換行列をトランスフォームに合わせてセットする
            // GL.MultMatrix(transform.localToWorldMatrix);

            // ラインを描画する
            GL.Begin(GL.LINES);

            foreach (var line in s_Lines)
            {
                GL.Color(line.Color);
                GL.Vertex3(line.Start.x, line.Start.y, line.Start.z);
                GL.Vertex3(line.End.x, line.End.y, line.End.z);
            }

            GL.End();
            GL.PopMatrix();
        }

        public static void RenderOneStroke(Transform transform)
        {
            if (LineMaterial == null) { return; }

            LineMaterial.SetPass(0);

            GL.PushMatrix();

            // 描画用の変換行列をトランスフォームに合わせてセットする
            // GL.MultMatrix(transform.localToWorldMatrix);

            // ラインを描画する
            GL.Begin(GL.LINES);

            foreach (var strokeData in s_Strokes)
            {
                bool first = true;
                Vector3 preVector = default(Vector3);

                for (int i = 0; i < strokeData.Stroke.Count; i++)
                {
                    var stroke = strokeData.Stroke[i];

                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        GL.Color(strokeData.CalcColor(i));

                        GL.Vertex3(preVector.x, preVector.y, preVector.z);
                        GL.Vertex3(stroke.x, stroke.y, stroke.z);
                    }

                    preVector = stroke;
                }

                if (strokeData.Close && strokeData.Stroke.Count() > 1)
                {
                    var lastVector = strokeData.Stroke.Last();
                    var firstVector = strokeData.Stroke.First();

                    GL.Vertex3(lastVector.x, lastVector.y, lastVector.z);
                    GL.Vertex3(firstVector.x, firstVector.y, firstVector.z);
                }
            }

            GL.End();
            GL.PopMatrix();
        }

        public static void Clear()
        {
            foreach (var data in s_Strokes)
            {
                data.Dispose();
            }

            s_Lines.Clear();
            s_Strokes.Clear();
        }

        public static void DrawLine(Vector3 start, Vector3 end, Color color)
        {
            s_Lines.Add(new GLLineData(start, end, color));
        }

        public static void DrawLine(Vector3 start, Vector3 end)
        {
            s_Lines.Add(new GLLineData(start, end, DefaultColor));
        }

        public static void DrawLine(OrientedSegment segment, Color color)
        {
            s_Lines.Add(new GLLineData(segment.InitialPoint, segment.TerminalPoint, color));
        }

        public static void DrawLine(OrientedSegment segment)
        {
            s_Lines.Add(new GLLineData(segment.InitialPoint, segment.TerminalPoint, DefaultColor));
        }

        public static void DrawLines(IEnumerable<OrientedSegment> segments, Color color)
        {
            s_Lines.AddRange(segments.Select(x => new GLLineData(x.InitialPoint, x.TerminalPoint, color)));
        }

        public static void DrawLines(IEnumerable<OrientedSegment> segments, Color start, Color end)
        {
            var count = segments.Count();

            for (int i = 0; i < count; i++)
            {
                s_Lines.Add(new GLLineData(segments.ElementAt(i), Color.Lerp(start, end, (float)i / (float)count)));
            }
        }

        public static void DrawLines(IEnumerable<OrientedSegment> segments)
        {
            s_Lines.AddRange(segments.Select(x => new GLLineData(x.InitialPoint, x.TerminalPoint, DefaultColor)));
        }

        public static void DrawOneStroke(IEnumerable<Vector3> strokes, Color color, bool close = false)
        {
            s_Strokes.Add(new GLStrokeData(strokes, color, close));
        }

        public static void DrawOneStroke(IEnumerable<Vector3> strokes, Color start, Color end, bool close = false)
        {
            s_Strokes.Add(new GLStrokeData(strokes, start, end, close));
        }

        public static void DrawOneStroke(IEnumerable<Vector3> strokes, bool close = false)
        {
            s_Strokes.Add(new GLStrokeData(strokes, DefaultColor, close));
        }

        /// <summary>
        /// 球体を描画する
        /// </summary>
        /// <param name="position">球体の中心位置</param>
        /// <param name="size">球体の直径</param>
        /// <param name="color">球体の色</param>
        public static void DrawSphere(Vector3 position, float size, Color color)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, size * Vector3.one);

            MaterialPropertyBlock property = new MaterialPropertyBlock();
            property.SetColor("_Color", color);

            Graphics.DrawMesh(UniDrawResources.Instance.Sphere, matrix, UniDrawResources.Instance.DefaultMaterial, 0, null, 0, property);
        }

        /// <summary>
        /// 球体を描画する
        /// </summary>
        /// <param name="position">球体の中心位置</param>
        /// <param name="size">球体の直径</param>
        /// <param name="material">球体のマテリアル</param>
        public static void DrawSphere(Vector3 position, float size, Material material)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, size * Vector3.one);

            Graphics.DrawMesh(UniDrawResources.Instance.Sphere, matrix, material, 0);
        }

        /// <summary>
        /// キューブを描画する
        /// </summary>
        /// <param name="position">キューブの中心位置</param>
        /// <param name="rotation">キューブの回転</param>
        /// <param name="size">キューブのサイズ</param>
        /// <param name="color">キューブの色</param>
        public static void DrawCube(Vector3 position, Quaternion rotation, float size, Color color)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, size * Vector3.one);

            MaterialPropertyBlock property = new MaterialPropertyBlock();
            property.SetColor("_Color", color);

            Graphics.DrawMesh(UniDrawResources.Instance.Cube, matrix, UniDrawResources.Instance.DefaultMaterial, 0, null, 0, property);
        }

        /// <summary>
        /// キューブを描画する
        /// </summary>
        /// <param name="position">キューブの中心位置</param>
        /// <param name="size">キューブの直径</param>
        /// <param name="material">キューブのマテリアル</param>
        public static void DrawCube(Vector3 position, Quaternion rotation, float size, Material material)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, size * Vector3.one);

            Graphics.DrawMesh(UniDrawResources.Instance.Cube, matrix, material, 0);
        }

        #endregion Static

        [Serializable]
        private readonly struct GLLineData
        {
            [SerializeField]
            public readonly Vector3 Start;

            [SerializeField]
            public readonly Vector3 End;

            [SerializeField]
            public readonly Color Color;

            public GLLineData(Vector3 start, Vector3 end, Color color)
            {
                Start = start;
                End = end;
                Color = color;
            }

            public GLLineData(OrientedSegment segment, Color color)
            {
                Start = segment.InitialPoint;
                End = segment.TerminalPoint;
                Color = color;
            }
        }

        [Serializable]
        private struct GLStrokeData : IDisposable
        {
            [SerializeField]
            public List<Vector3> Stroke;

            [SerializeField]
            public Color StartColor;

            [SerializeField]
            public Color EndColor;

            [SerializeField]
            public bool Close;

            public GLStrokeData(IEnumerable<Vector3> stroke, Color color, bool close = false)
            {
                Stroke = ListPool<Vector3>.Get();
                Stroke.AddRange(stroke);

                StartColor = color;
                EndColor = color;
                Close = close;
            }

            public GLStrokeData(IEnumerable<Vector3> stroke, Color start, Color end, bool close = false)
            {
                Stroke = ListPool<Vector3>.Get();
                Stroke.AddRange(stroke);

                StartColor = start;
                EndColor = end;
                Close = close;
            }

            public Color CalcColor(int index)
            {
                return Color.Lerp(StartColor, EndColor, (float)index / (float)Stroke.Count);
            }

            public void Dispose()
            {
                ListPool<Vector3>.Release(Stroke);
            }
        }
    }
}