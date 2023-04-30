using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yggdrasill;

namespace Yggdrasill.Develop
{
    [CreateAssetMenu(fileName = "UniConsoleGenerator", menuName = "Yggdrasill/Console/UniConsoleGenerator")]
    public class UniConsoleGenerator : SingletonResource<UniConsoleGenerator>
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeOnLoad()
        {
            if (UniDevelop.Initialized) { return; }

            if (Debug.isDebugBuild || Instance.m_GenerateOnRelese)
            {
                if (Instance.m_GenerateEnabled)
                {
                    var target = Instance.m_GenerateTarget.GetComponent<IUniConsole>();

                    if (target != null)
                    {
                        var generated = Instantiate(Instance.m_GenerateTarget);
                        generated.name = Instance.m_GenerateTarget.name;

                        Debug.LogWarning($"UniConsoleGenerator generate IUniConsole object automaticaly. If you want change this behaiviour, please check UniConsoleGenerator instance. (Click this message to find the UniConsoleGenerator instance)", Instance);
                    }
                }
                else
                {
                    UniConsoleStab.Generate();
                }
            }
            else
            {
                UniConsoleStab.Generate();
            }
        }

        [Header(nameof(UniConsoleGenerator))]
        [SerializeField]
        private bool m_GenerateEnabled = false;

        [SerializeField]
        private bool m_GenerateOnRelese = false;

        [SerializeField]
        private GameObject m_GenerateTarget = default;
    }
}