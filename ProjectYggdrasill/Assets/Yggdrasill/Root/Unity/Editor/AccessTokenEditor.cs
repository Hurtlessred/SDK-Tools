using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Yggdrasill
{
    [CustomEditor(typeof(AccessToken))]
    public class AccessTokenEditor : UnityEditor.Editor
    {
        private string m_ID = default;
        private string m_Key = default;
        private string m_PassWord = default;

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2));

            AccessToken obj = target as AccessToken;

            m_ID = EditorGUILayout.TextField("ID", m_ID);
            m_Key = EditorGUILayout.TextField("Key", m_Key);
            m_PassWord = EditorGUILayout.TextField("PassWord", m_PassWord);

            if (GUILayout.Button("Encrypte"))
            {
                if (!string.IsNullOrEmpty(m_ID))
                {
                    obj.SetID(m_ID, m_PassWord);
                }

                if (!string.IsNullOrEmpty(m_Key))
                {
                    obj.SetKey(m_Key, m_PassWord);
                }

                m_ID = string.Empty;
                m_Key = string.Empty;
            }

            if (GUILayout.Button("Decrypte"))
            {
                m_ID = obj.DecrypteID(m_PassWord);
                m_Key = obj.DecrypteKey(m_PassWord);
            }
        }
    }
}