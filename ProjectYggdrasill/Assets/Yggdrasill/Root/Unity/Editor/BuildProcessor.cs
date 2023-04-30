using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Yggdrasill
{
    public class BuildProcessor : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        private const string m_KeyForceSingleInstance = "Yggdrasill.BuildProcessor.ForceSingleInstance";

        public int callbackOrder => 10;

        public void OnPostprocessBuild(BuildReport report)
        {
            if (!InitializerBase.IsExist || !InitializerBase.BuildSettings.EnableOverrideBuildSettings) { return; }

            Debug.LogWarning("PlayerSettings override in Postprocess");

            EditorPrefs.SetBool(m_KeyForceSingleInstance, PlayerSettings.forceSingleInstance);

            PlayerSettings.forceSingleInstance = InitializerBase.BuildSettings.ForceSingleInstance;
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!InitializerBase.IsExist || !InitializerBase.BuildSettings.EnableOverrideBuildSettings) { return; }

            PlayerSettings.forceSingleInstance = EditorPrefs.GetBool(m_KeyForceSingleInstance);
        }
    }
}