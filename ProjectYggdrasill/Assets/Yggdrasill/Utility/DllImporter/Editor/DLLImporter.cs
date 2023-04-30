using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Yggdrasill.Editor;

namespace Yggdrasill.DLLImporter.Editor
{
    /// <summary>
    /// Tools for DLL importing
    /// </summary>
    public class DLLImporter : EditorWindow
    {
        private static class ProcessProvider
        {
            private static System.Diagnostics.Process m_Cmd;

            public static System.Diagnostics.Process Cmd
            {
                get
                {
                    if (m_Cmd == null)
                    {
                        m_Cmd = new System.Diagnostics.Process();
                        EditorApplicationUtility.EditorApplicationQuit += () => { m_Cmd.Close(); };
                    }

                    return m_Cmd;
                }
            }
        }

        #region Static

        private const string IMPORT_DLL_FOLDER_PATH_KEY = "importDLLFolderPath";
        private const string EXPORT_DLL_FOLDER_PATH_KEY = "exportDLLFolderPath";
        private const string MS_BUILD_PATH_KEY = "msBuildPath";
        private const string SOLUTION_FILE_PATH_KEY = "solutionFilePath";
        private const string SELECT_BUILD_PATH_COUNT_KEY = "buildPathCount";
        private const string SELECT_IMPORT_EXPORT_PATH_COUNT_KEY = "importExportPathCount";

        private const string DefaultMsBuildPath = "C:\\Program Files (x86)\\Microsoft Visual Studio\\2017\\Community\\MSBuild\\15.0\\Bin\\MSBuild.exe";

        private const int SaveCount = 3;

        [MenuItem("Yggdrasill/Window/DLL Importer")]
        private static void Open()
        {
            GetWindow<DLLImporter>(nameof(DLLImporter));
        }

        #endregion Static

        private readonly string[] m_BuildMode = new string[2] { "Debug", "Release" };

        private int m_SelectedBuild;

        private List<string> m_Indexes = new List<string>();

        private string[] Indexes => m_Indexes.ToArray();

        private int m_IndexBuildPath = 0;
        private List<string> m_MsBuildPath = new List<string>();
        private List<string> m_SolutionFilePath = new List<string>();

        private int m_IndexTargetPath = 0;
        private List<string> m_ImportFolderPath = new List<string>();
        private List<string> m_ExportFolderPath = new List<string>();

        private void Awake()
        {
            for (var i = 0; i < SaveCount; i++)
            {
                m_Indexes.Add(i.ToString());

                m_MsBuildPath.Add(DefaultMsBuildPath);
                m_SolutionFilePath.Add("");
                m_ImportFolderPath.Add("");
                m_ExportFolderPath.Add("");
            }

            LoadPrefs(false);
        }

        private void OnGUI()
        {
            m_SelectedBuild = GUILayout.Toolbar(m_SelectedBuild, m_BuildMode);

            EditorGUILayout.Space();

            m_IndexBuildPath = GUILayout.Toolbar(m_IndexBuildPath, Indexes);

            BuildPath(m_IndexBuildPath);

            if (GUILayout.Button("Build"))
            {
                Build(m_SelectedBuild, m_IndexBuildPath);
            }

            if (GUILayout.Button("Open .Sln"))
            {
                OpenSln(m_IndexBuildPath);
            }

            EditorGUILayout.Space();

            m_IndexTargetPath = GUILayout.Toolbar(m_IndexTargetPath, Indexes);

            TargetPath(m_IndexTargetPath);

            if (GUILayout.Button("Import"))
            {
                Import(m_SelectedBuild, m_IndexTargetPath);
            }

            EditorGUILayout.Space();

            GUILayout.Label("Settings");

            using (new GUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Load Settings", GUILayout.MinWidth(100)))
                {
                    LoadPrefs();
                }

                if (GUILayout.Button("Save Settings", GUILayout.MinWidth(100)))
                {
                    SavePrefs();
                }
            }
        }

        private void BuildPath(int index)
        {
            if (index >= SaveCount) { index = SaveCount; }

            m_MsBuildPath[index] = EditorGUILayout.TextField("MSBuild Path", m_MsBuildPath[index]);
            m_SolutionFilePath[index] = EditorGUILayout.TextField(".Sln File Path", m_SolutionFilePath[index]);
        }

        private void TargetPath(int index)
        {
            if (index >= SaveCount) { index = SaveCount; }

            m_ImportFolderPath[index] = EditorGUILayout.TextField("Import Folder Path", m_ImportFolderPath[index]);
            m_ExportFolderPath[index] = EditorGUILayout.TextField("Export Folder Path", m_ExportFolderPath[index]);
        }

        private void Build(int mode, int index)
        {
            ProcessProvider.Cmd.StartInfo.FileName = Environment.GetEnvironmentVariable("ComSpec");
            ProcessProvider.Cmd.StartInfo.UseShellExecute = false;
            ProcessProvider.Cmd.StartInfo.RedirectStandardOutput = true;
            ProcessProvider.Cmd.StartInfo.RedirectStandardInput = false;
            //ProcessProvider.Cmd.StartInfo.CreateNoWindow = true;

            var buildOption = "/p:Configuration=" + m_BuildMode[mode];

            ProcessProvider.Cmd.StartInfo.Arguments = "/c \"chcp 65001 && \"" + m_MsBuildPath[index] + "\" \"" + m_SolutionFilePath[index] + "\" /t:clean;rebuild " + buildOption + "\"";
            Debug.Log(ProcessProvider.Cmd.StartInfo.Arguments);
            ProcessProvider.Cmd.Start();

            var buildResult = ProcessProvider.Cmd.StandardOutput.ReadToEnd();

            ProcessProvider.Cmd.WaitForExit();

            Debug.Log(buildResult);
        }

        private void OpenSln(int index)
        {
            if (!File.Exists(m_SolutionFilePath[index])) { return; }

            System.Diagnostics.Process.Start(m_SolutionFilePath[index]);
        }

        private void Import(int mode, int index)
        {
            var files = Directory.GetFiles(m_ImportFolderPath[index] + "\\" + m_BuildMode[mode] + "\\");

            Debug.Log(m_ImportFolderPath[index] + "\\" + m_BuildMode[mode]);
            Debug.Log(files.Length);

            files.ToList().ForEach(file =>
            {
                var fileName = Path.GetFileName(file);
                var destFile = Path.Combine(m_ExportFolderPath[index], fileName);
                File.Copy(file, destFile, true);
            });

            AssetDatabase.Refresh();
        }

        private void LoadPrefs(bool check = true)
        {
            if (check && !EditorUtility.DisplayDialog("Load", "Load the settings.", "OK", "Cancel")) { return; }

            m_IndexTargetPath = EditorPrefs.GetInt(SELECT_IMPORT_EXPORT_PATH_COUNT_KEY);
            m_IndexBuildPath = EditorPrefs.GetInt(SELECT_BUILD_PATH_COUNT_KEY);

            m_MsBuildPath = EditorPrefsUtility.GetString(MS_BUILD_PATH_KEY, SaveCount, DefaultMsBuildPath);
            m_SolutionFilePath = EditorPrefsUtility.GetString(SOLUTION_FILE_PATH_KEY, SaveCount);
            m_ImportFolderPath = EditorPrefsUtility.GetString(IMPORT_DLL_FOLDER_PATH_KEY, SaveCount);
            m_ExportFolderPath = EditorPrefsUtility.GetString(EXPORT_DLL_FOLDER_PATH_KEY, SaveCount);
        }

        private void SavePrefs(bool check = true)
        {
            if (check && !EditorUtility.DisplayDialog("Save", "Save the settings.", "OK", "Cancel")) { return; }

            EditorPrefs.SetInt(SELECT_IMPORT_EXPORT_PATH_COUNT_KEY, m_IndexTargetPath);
            EditorPrefs.SetInt(SELECT_BUILD_PATH_COUNT_KEY, m_IndexBuildPath);

            EditorPrefsUtility.SetString(MS_BUILD_PATH_KEY, m_MsBuildPath);
            EditorPrefsUtility.SetString(SOLUTION_FILE_PATH_KEY, m_SolutionFilePath);
            EditorPrefsUtility.SetString(IMPORT_DLL_FOLDER_PATH_KEY, m_ImportFolderPath);
            EditorPrefsUtility.SetString(EXPORT_DLL_FOLDER_PATH_KEY, m_ExportFolderPath);
        }
    }
}