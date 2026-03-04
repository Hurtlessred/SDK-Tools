using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace SDKTools.Editor
{
    /// <summary>
    /// Manage symbols for Unity project
    /// </summary>
    [CreateAssetMenu(fileName = "SymbolDefinition", menuName = "SDKTools/SymbolDefinition")]
    public class SymbolDefinition : ScriptableObject
    {
        #region Static

        /// <summary>
        /// Make string for specify symbols
        /// </summary>
        /// <param name="includes">Symbols to add</param>
        /// <param name="excludes">Symbols to remove</param>
        /// <returns>String obtained</returns>
        public static string Define(IEnumerable<string> includes, IEnumerable<string> excludes)
        {
            var symbols = PlayerSettings
                .GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup)
                .Split(';')
                .ToList();

            foreach (var exclude in excludes)
            {
                var str = exclude;

                if (symbols.Contains(str))
                {
                    symbols.Remove(str);
                }
            }

            foreach (var include in includes)
            {
                var str = include;

                if (!symbols.Contains(str))
                {
                    symbols.Add(str);
                }
            }

            return string.Join(";", symbols);
        }

        /// <summary>
        /// Apply defines to Unity project
        /// </summary>
        /// <param name="includes">Symbols to add</param>
        /// <param name="excludes">Symbols to remove</param>
        public static void UpdateDefine(IEnumerable<string> includes, IEnumerable<string> excludes)
        {
            var symbols = Define(includes, excludes);

            PlayerSettings.SetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup, symbols);
        }

        /// <summary>
        /// Output symbols string to the Debug Log
        /// </summary>
        /// <param name="includes">Symbols to add</param>
        /// <param name="excludes">Symbols to remove</param>
        public static void DefineToLog(IEnumerable<string> includes, IEnumerable<string> excludes)
        {
            var symbols = Define(includes, excludes);

            Debug.Log($"DefineToLog : {symbols}");
        }

        /// <summary>
        /// Apply all defines to Unity project
        /// </summary>
        public static void UpdateAllDefine()
        {
            var symbols = Resources.LoadAll<SymbolDefinition>("");

            foreach (var define in symbols)
            {
                Debug.Log($"[SDKTools] UpdateDefine : {define.name}");

                UpdateDefine(define.Include, define.Exclude);
            }
        }

        [DidReloadScripts]
        private static void UpdateDefineOnLoad()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { return; }

            // Debug.Log($"[SDKTools] UpdateDefineOnReload");

            UpdateAllDefine();
        }

        #endregion Static

        #region Inspector

        [SerializeField]
        private string[] m_Include = default;

        /// <summary>
        /// Symbols to add
        /// </summary>
        public string[] Include
        { get { return m_Include; } }

        [SerializeField]
        private string[] m_Exclude = default;

        /// <summary>
        /// Symbols to remove
        /// </summary>
        public string[] Exclude
        { get { return m_Exclude; } }

        #endregion Inspector

        [ContextMenu("DefineUpdate")]
        private void UpdateDefineByMenu()
        {
            UpdateDefine(Include, Exclude);
        }

        [ContextMenu("DefineToLog")]
        private void DefineToLogByMenu()
        {
            DefineToLog(Include, Exclude);
        }
    }
}