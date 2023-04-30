using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

namespace Yggdrasill.Draw
{
    public static class UniDraw
    {
        #region Static

        public static Material LineMaterial { get; set; }
        public static Color DefaultColor { get; set; } = Color.white;

        private static List<GLLineData> s_Lines = new List<GLLineData>();
        private static List<GLStrokeData> s_Strokes = new List<GLStrokeData>();

        private static CompositeDisposable s_Disposables = new CompositeDisposable();

        static UniDraw()
        {
            if (LineMaterial == null)
            {
                Shader shader = Shader.Find("Hidden/Internal-Colored");

                LineMaterial = new Material(shader);

                // Unity has a built-in shader that is useful for drawing simple colored things.
                LineMaterial.hideFlags = HideFlags.HideAndDontSave;

                // Turn on alpha blending
                LineMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                LineMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

                // Turn backface culling off
                LineMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);

                // Turn off depth writes
                LineMaterial.SetInt("_ZWrite", 0);
            }

            Observable.EveryEndOfFrame().Subscribe(_ => Clear()).AddTo(s_Disposables);
            Observable.OnceApplicationQuit().Subscribe(_ => Destruct()).AddTo(s_Disposables);
        }

        private static void Destruct()
        {
            s_Disposables.Dispose();
        }

        internal static void RenderLine(Transform transform)
        {
            if (LineMaterial == null) { return; }

            LineMaterial.SetPass(0);

            GL.PushMatrix();

            // Set transformation matrix for drawing to match our transform
            // GL.MultMatrix(transform.localToWorldMatrix);

            // Draw lines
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

        internal static void RenderOneStroke(Transform transform)
        {
            if (LineMaterial == null) { return; }

            LineMaterial.SetPass(0);

            GL.PushMatrix();

            // Set transformation matrix for drawing to match our transform
            // GL.MultMatrix(transform.localToWorldMatrix);

            // Draw lines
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

        private static void Clear()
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
        /// Draw a sphere to display
        /// </summary>
        /// <param name="position">Center position of the sphere</param>
        /// <param name="size">The sphere diameter</param>
        /// <param name="color">The sphere color</param>
        public static void DrawSphere(Vector3 position, float size, Color color)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, size * Vector3.one);

            MaterialPropertyBlock property = new MaterialPropertyBlock();
            property.SetColor("_Color", color);

            Graphics.DrawMesh(UniDrawResources.Instance.Sphere, matrix, UniDrawResources.Instance.DefaultMaterial, 0, null, 0, property);
        }

        /// <summary>
        /// Draw a sphere to display
        /// </summary>
        /// <param name="position">Center position of the sphere</param>
        /// <param name="size">The sphere diameter</param>
        /// <param name="material">The sphere material</param>
        public static void DrawSphere(Vector3 position, float size, Material material)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, size * Vector3.one);

            Graphics.DrawMesh(UniDrawResources.Instance.Sphere, matrix, material, 0);
        }

        /// <summary>
        /// Draw a cube to display
        /// </summary>
        /// <param name="position">Center position of the cube</param>
        /// <param name="rotation">Rotation of the cube</param>
        /// <param name="size">The cube size</param>
        /// <param name="color">the cube color</param>
        public static void DrawCube(Vector3 position, Quaternion rotation, float size, Color color)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, size * Vector3.one);

            MaterialPropertyBlock property = new MaterialPropertyBlock();
            property.SetColor("_Color", color);

            Graphics.DrawMesh(UniDrawResources.Instance.Cube, matrix, UniDrawResources.Instance.DefaultMaterial, 0, null, 0, property);
        }

        /// <summary>
        /// Draw a cube to display
        /// </summary>
        /// <param name="position">Center position of the sphere</param>
        /// <param name="size">The sphere diameter</param>
        /// <param name="material">The sphere material</param>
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
            readonly public Vector3 Start;

            [SerializeField]
            readonly public Vector3 End;

            [SerializeField]
            readonly public Color Color;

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
            private static ListPool<Vector3> s_Pool = new ListPool<Vector3>();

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
                Stroke = s_Pool.Rent();
                Stroke.AddRange(stroke);

                StartColor = color;
                EndColor = color;
                Close = close;
            }

            public GLStrokeData(IEnumerable<Vector3> stroke, Color start, Color end, bool close = false)
            {
                Stroke = s_Pool.Rent();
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
                s_Pool.Return(Stroke);
            }
        }
    }
}