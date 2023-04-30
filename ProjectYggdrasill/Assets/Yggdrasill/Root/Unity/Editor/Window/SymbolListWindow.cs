using System;
using UnityEditor;
using UnityEngine;

namespace Yggdrasill.Editor
{
    public sealed class SymbolListWindow : EditorWindow
    {
        private Vector2 m_ScrollPos;

        [MenuItem("Yggdrasill/Window/Symbol List")]
        private static void Open()
        {
            GetWindow<SymbolListWindow>("Symbol List");
        }

        private void OnGUI()
        {
            m_ScrollPos = EditorGUILayout.BeginScrollView(m_ScrollPos, GUILayout.Height(position.height));

            var defines = EditorUserBuildSettings.activeScriptCompilationDefines;

            Array.Sort(defines);

            foreach (var define in defines)
            {
                EditorGUILayout.BeginHorizontal(GUILayout.Height(20));

                if (GUILayout.Button("Copy", GUILayout.Width(50), GUILayout.Height(20)))
                {
                    EditorGUIUtility.systemCopyBuffer = define;
                }

                EditorGUILayout.SelectableLabel(define, GUILayout.Height(20));

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();
        }
    }
}