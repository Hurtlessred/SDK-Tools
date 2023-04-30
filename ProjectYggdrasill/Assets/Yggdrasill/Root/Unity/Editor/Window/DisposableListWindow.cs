using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Yggdrasill.Editor
{
    public class DisposableListWindow : EditorWindow
    {
        [MenuItem("Yggdrasill/Window/Disposable List")]
        private static void Open()
        {
            GetWindow<DisposableListWindow>("DisposableList");
        }

        private Vector2 m_ScrollPos;
        //private bool m_ClearOnPlay = true;

        private void OnGUI()
        {
            //m_ClearOnPlay = EditorGUILayout.Toggle("Clear on Play", m_ClearOnPlay, GUILayout.ExpandWidth(true), GUILayout.Height(20));

            if (GUILayout.Button("Clear", GUILayout.ExpandWidth(true), GUILayout.Height(20)))
            {
                DisposableCash.Clear();
            }

            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));

            m_ScrollPos = EditorGUILayout.BeginScrollView(m_ScrollPos);

            using (new GUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField($"False Item Count", GUILayout.MinWidth(300), GUILayout.MaxWidth(500));

                var GUIEnabled = GUI.enabled;

                GUI.enabled = false;
                //EditorGUILayout.TextField(ManageableCash.Managebles.Where(x => !x.Initialized).Count().ToString());
                //EditorGUILayout.TextField(ManageableCash.Managebles.Where(x => !x.Terminated).Count().ToString());
                EditorGUILayout.TextField(DisposableCash.Disposables.Where(x => !x.Disposed).Count().ToString());
                GUI.enabled = GUIEnabled;
            }

            using (new GUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField($"Disposable Item Name", GUILayout.MinWidth(300), GUILayout.MaxWidth(500));

                var GUIEnabled = GUI.enabled;

                GUI.enabled = false;
                //EditorGUILayout.TextField("Initialized");
                //EditorGUILayout.TextField("Terminated");
                EditorGUILayout.TextField("Disposed");
                GUI.enabled = GUIEnabled;
            }

            foreach (var item in DisposableCash.Disposables)
            {
                using (new GUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(item.Name, GUILayout.MinWidth(300), GUILayout.MaxWidth(500));

                    var GUIColor = GUI.color;
                    var GUIEnabled = GUI.enabled;

                    GUI.enabled = false;

                    /*
                    if (item.Initialized)
                    {
                        GUI.color = Color.green;
                    }
                    else
                    {
                        GUI.color = Color.red;
                    }

                    EditorGUILayout.TextField(item.Initialized.ToString());
                    
                    if (item.Terminated)
                    {
                        GUI.color = Color.green;
                    }
                    else
                    {
                        GUI.color = Color.red;
                    }

                    EditorGUILayout.TextField(item.Terminated.ToString());
                    */

                    if (item.Disposed)
                    {
                        GUI.color = Color.green;
                    }
                    else
                    {
                        GUI.color = Color.red;
                    }

                    EditorGUILayout.TextField(item.Disposed.ToString());

                    GUI.enabled = GUIEnabled;
                    GUI.color = GUIColor;
                }
            }

            EditorGUILayout.EndScrollView();
        }
    }
}