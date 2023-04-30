using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Yggdrasill.Editor
{
    public abstract class BrakableEditorWindow : EditorWindow, IBrakable
    {
        #region IBrakable

        public abstract new string name { get; }

        public abstract void OnBrake();

        #endregion IBrakable

        public BrakableEditorWindow()
        {
            BrakableCash.Add(this);
        }

        private void OnDisable()
        {
            BrakableCash.Remove(this);
        }
    }

    public sealed class BrakableListWindow : BrakableEditorWindow
    {
        public override string name => nameof(BrakableListWindow);
        public override void OnBrake() { }

        private GameObject m_Target;
        private Vector2 m_ScrollPos;
        
        [MenuItem("Yggdrasill/Window/Brakable List")]
        private static void Open()
        {
            GetWindow<BrakableListWindow>("BrakableList");
        }

        private void OnGUI()
        {
            m_Target = EditorGUILayout.ObjectField( "BrakeTarget", m_Target, typeof(GameObject), true) as GameObject;

            if (m_Target != null)
            {
                var brakables = m_Target.GetComponentsInChildren<IBrakable>();

                if (brakables.Count() == 0)
                {
                    Debug.LogWarning("Target is not brakable");
                    m_Target = null;
                }
                else
                {
                    foreach (var item in brakables)
                    {
                        EditorGUILayout.BeginHorizontal(GUILayout.Height(20));

                        if (GUILayout.Button("Brake", GUILayout.Width(50), GUILayout.Height(20)))
                        {
                            item.OnBrake();
                        }

                        EditorGUILayout.SelectableLabel(item.name, GUILayout.Height(20));

                        EditorGUILayout.EndHorizontal();
                    }
                }
            }

            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));

            if (GUILayout.Button("Clear", GUILayout.ExpandWidth(true), GUILayout.Height(20)))
            {
                BrakableCash.Clear();
            }

            m_ScrollPos = EditorGUILayout.BeginScrollView(m_ScrollPos, GUILayout.Height(position.height));

            foreach (var item in BrakableCash.Brakables)
            {
                EditorGUILayout.BeginHorizontal(GUILayout.Height(20));

                if (GUILayout.Button("Brake", GUILayout.Width(50), GUILayout.Height(20)))
                {
                    item.OnBrake();
                }

                EditorGUILayout.SelectableLabel(item.name, GUILayout.Height(20));

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();
        }
    }
}