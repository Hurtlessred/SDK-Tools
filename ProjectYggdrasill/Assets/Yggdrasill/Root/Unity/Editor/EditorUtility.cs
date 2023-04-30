using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace Yggdrasill.Editor
{
    [InitializeOnLoad]
    public static class EditorApplicationUtility
    {
        private const BindingFlags BINDING_ATTR = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic;

        private static readonly FieldInfo m_info = typeof(EditorApplication).GetField("editorApplicationQuit", BINDING_ATTR);

        public static UnityAction EditorApplicationQuit
        {
            get
            {
                return m_info.GetValue(null) as UnityAction;
            }

            set
            {
                var functions = m_info.GetValue(null) as UnityAction;
                functions += value;
                m_info.SetValue(null, functions);
            }
        }
    }

    public static class EditorPrefsUtility
    {
        public static void SetString(string key, IEnumerable<string> enumerable)
        {
            if (key == null || enumerable == null) { return; }

            for (var i = 0; i < enumerable.Count(); i++)
            {
                EditorPrefs.SetString(key + i.ToString(), enumerable.ElementAt(i));
            }
        }

        public static List<string> GetString(string key, int size, string @default = "")
        {
            var result = new List<string>();

            if (key == null || key == "")
            {
                Debug.LogWarning("EditorPrefs : key is not valid. Set default string");

                for (var i = 0; i < size; i++)
                {
                    result.Add(@default);
                }

                return result;
            }

            for (var i = 0; i < size; i++)
            {
                var str = EditorPrefs.GetString(key + i.ToString());

                if (str == null)
                {
                    Debug.LogWarning("EditorPrefs : Prefs is not found. Set default string");
                    str = @default;
                }
                else if (str == "")
                {
                    str = @default;
                }

                result.Add(str);
            }

            return result;
        }
    }
}