using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SDKTools.ModuleFolderManager.Editor
{
    /// <summary>
    /// Chenge settings of module folders
    /// </summary>
    public class ModuleFolderManager : EditorWindow
    {
        /// <summary>
        /// Information of target folder
        /// </summary>
        public class TargetFolder
        {
            /// <summary>
            /// Folder path for the meta file
            /// </summary>
            public string MetaFolderPath { get; internal set; }

            /// <summary>
            /// Path
            /// </summary>
            public string Path { get; internal set; }

            /// <summary>
            /// Folder name
            /// </summary>
            public string Name { get; internal set; }

            /// <summary>
            /// Folder path
            /// </summary>
            public string FolderPath { get; internal set; }

            /// <summary>
            /// DirectoryInfo
            /// </summary>
            public DirectoryInfo Info { get; internal set; }

            /// <summary>
            /// Flag of enable
            /// </summary>
            public bool Enable { get; internal set; }

            /// <summary>
            /// Flag of hidden
            /// </summary>
            public bool Hidden
            {
                get { return (Info.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden; }

                set
                {
                    if (value)
                    {
                        Info.Attributes = Info.Attributes | FileAttributes.Hidden;
                    }
                    else
                    {
                        Info.Attributes = Info.Attributes & ~FileAttributes.Hidden;
                    }
                }
            }

            /// <summary>
            /// Name of meta file
            /// </summary>
            public string MetaName
            {
                get { return Name + DotMeta; }
            }

            /// <summary>
            /// Path for the Keeping meta file
            /// </summary>
            public string KeepMetaPath
            {
                get { return System.IO.Path.Combine(MetaFolderPath, MetaName); }
            }

            /// <summary>
            /// Path for the Using meta file
            /// </summary>
            public string UseMetaPath
            {
                get { return System.IO.Path.Combine(FolderPath, MetaName); }
            }

            /// <summary>
            /// Constructor
            /// </summary>
            /// <param name="metaFolderPath"></param>
            public TargetFolder(string metaFolderPath)
            {
                MetaFolderPath = metaFolderPath;
            }

            /// <summary>
            /// Try move meta file keeping to using
            /// </summary>
            /// <param name="overwrite"></param>
            /// <returns></returns>
            public bool KeepToUse(bool overwrite = false)
            {
                if (!File.Exists(KeepMetaPath))
                {
                    Debug.LogError($"{KeepMetaPath} was not found.");
                    return false;
                }

                if (overwrite)
                {
                    File.Copy(KeepMetaPath, UseMetaPath, true);
                }
                else if (!File.Exists(UseMetaPath))
                {
                    File.Copy(KeepMetaPath, UseMetaPath, false);
                }

                return true;
            }

            /// <summary>
            /// Try move meta file using to keeping
            /// </summary>
            /// <param name="overwrite"></param>
            /// <returns></returns>
            public bool UseToKeep(bool overwrite = false)
            {
                if (!File.Exists(UseMetaPath))
                {
                    Debug.LogError($"{UseMetaPath} was not found.");
                    return false;
                }

                if (overwrite)
                {
                    File.Copy(UseMetaPath, KeepMetaPath, true);
                }
                else if (!File.Exists(KeepMetaPath))
                {
                    File.Copy(UseMetaPath, KeepMetaPath, false);
                }

                return true;
            }

            /// <summary>
            /// Delete meta file in using folder
            /// </summary>
            public void DeleteUseMeta()
            {
                if (!File.Exists(UseMetaPath))
                {
                    Debug.LogError($"{UseMetaPath} was not found.");
                    return;
                }

                File.Delete(UseMetaPath);
            }
        }

        private const int SaveCount = 3;

        private const string DotMeta = ".meta";
        private const string Gitignore = ".gitignore";
        private const string TaragetFolderPathDefault = "TaragetFolderPath";

        private const string TaragetFolderPathKey = "ModuleFolderManager.TaragetFolderPathKey";

        private int m_IndexPath = 0;

        private string[] m_Indexes = new string[SaveCount];
        private string[] m_TaragetFolderPath = new string[SaveCount];

        private string m_MetaFolderPath;

        private bool m_AutoRefresh = true;

        private List<TargetFolder> m_TargetFolders = new List<TargetFolder>();

        private void Awake()
        {
            for (var i = 0; i < m_Indexes.Length; i++)
            {
                m_Indexes[i] = i.ToString();

                m_TaragetFolderPath[i] = TaragetFolderPathDefault;
            }

            LoadPath();
        }

        [MenuItem("SDKTools/Window/Module Folder Manager")]
        private static void Open()
        {
            var window = GetWindow<ModuleFolderManager>(nameof(ModuleFolderManager));
        }

        private void SavePath()
        {
            for (var i = 0; i < m_TaragetFolderPath.Length; i++)
            {
                EditorUserSettings.SetConfigValue(TaragetFolderPathKey + i.ToString(), m_TaragetFolderPath[i]);
            }
        }

        private void LoadPath()
        {
            for (var i = 0; i < m_TaragetFolderPath.Length; i++)
            {
                m_TaragetFolderPath[i] = EditorUserSettings.GetConfigValue(TaragetFolderPathKey + i.ToString());
            }
        }

        private void Apply()
        {
            if (m_TargetFolders == null) { return; }

            foreach (var target in m_TargetFolders)
            {
                if (target.Enable)
                {
                    target.Hidden = false;

                    target.KeepToUse();
                }
                else
                {
                    target.Hidden = true;

                    if (File.Exists(target.UseMetaPath))
                    {
                        target.UseToKeep();
                        target.DeleteUseMeta();
                    }
                }
            }

#if SDKTOOLS_ROOT_UNITY
            // UpdateSymbols();
#endif

			if (m_AutoRefresh)
            {
                AssetDatabase.Refresh();
            }
        }

#if SDKTOOLS_ROOT_UNITY
        private void UpdateSymbols()
        {
            if (m_TargetFolders == null) { return; }

            var include = m_TargetFolders.Where(x => !x.Hidden).Select(x => x.Name);
            var exclude = m_TargetFolders.Where(x => x.Hidden).Select(x => x.Name);

            SymbolDefinition.UpdateDefine(include, exclude);
        }
#endif

		private void ReplaceGitignore()
        {
            if (m_TargetFolders == null) { return; }

            var ignorePath = Path.Combine(m_TaragetFolderPath[m_IndexPath], Gitignore);

            try
            {
                using (var writer = File.CreateText(ignorePath))
                {
                    foreach (var target in m_TargetFolders)
                    {
                        writer.WriteLine(target.MetaName);
                    }

                    writer.WriteLine("!/.meta/*");
                }
            }
            catch (IOException)
            {
                Debug.LogError($"IOException");
            }
        }

        private void ReloadFolders()
        {
            if (!Directory.Exists(m_TaragetFolderPath[m_IndexPath]))
            {
                Debug.LogWarning($"Target folder not exists. : {m_TaragetFolderPath}");
                m_TargetFolders.Clear();
                return;
            }

            m_MetaFolderPath = Path.Combine(m_TaragetFolderPath[m_IndexPath], DotMeta);

            if (!Directory.Exists(m_MetaFolderPath))
            {
                var info = Directory.CreateDirectory(m_MetaFolderPath);

                if (info == null)
                {
                    Debug.LogError($"Fault to create folder. : {m_MetaFolderPath}");
                    return;
                }
            }

            var folders = Directory
                .EnumerateDirectories(m_TaragetFolderPath[m_IndexPath])
                .Where(x => !(Path.GetFileName(x).StartsWith(".")));

            m_TargetFolders.Clear();

            foreach (var folder in folders)
            {
                var target = new TargetFolder(m_MetaFolderPath)
                {
                    Path = folder,
                    Name = Path.GetFileName(folder),
                    FolderPath = Path.GetDirectoryName(folder),

                    Info = new DirectoryInfo(folder)
                };

                target.Enable = !target.Hidden;

                m_TargetFolders.Add(target);

                if (!File.Exists(target.KeepMetaPath))
                {
                    target.UseToKeep();
                }
                else
                {
                    if (target.Enable)
                    {
                        target.KeepToUse(true);
                    }
                }
            }

            ReplaceGitignore();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space();

            m_IndexPath = GUILayout.Toolbar(m_IndexPath, m_Indexes);

            m_TaragetFolderPath[m_IndexPath] = EditorGUILayout.TextField("TaragetFolderPath", m_TaragetFolderPath[m_IndexPath]);

            EditorGUILayout.BeginHorizontal();
            {
                if (GUILayout.Button("SavePath"))
                {
                    SavePath();

                    Debug.Log($"SavePath : Finish");
                }

                if (GUILayout.Button("LoadPath"))
                {
                    LoadPath();

                    Debug.Log($"LoadPath : Finish");
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            if (GUILayout.Button("Apply"))
            {
                Apply();

                Debug.Log($"Apply : Finish");
            }

            m_AutoRefresh = GUILayout.Toggle(m_AutoRefresh, "AutoRefresh");

            /*
            if (GUILayout.Button("ReplaceGitIgnore"))
            {
                ReplaceGitignore();

                Debug.Log($"ReplaceGitIgnore : Finish");
            }
            */

            EditorGUILayout.Space();

            if (GUILayout.Button("ReloadFolders"))
            {
                ReloadFolders();

                Debug.Log($"ReloadFolders : Finish");
            }

            if (m_TargetFolders != null)
            {
                foreach (var target in m_TargetFolders)
                {
                    target.Enable = GUILayout.Toggle(target.Enable, target.Name);
                }
            }
        }
    }
}