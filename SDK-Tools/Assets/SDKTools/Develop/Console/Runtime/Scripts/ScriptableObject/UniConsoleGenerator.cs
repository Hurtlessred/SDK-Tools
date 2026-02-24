using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SDKTools;

namespace SDKTools.Develop
{
    [CreateAssetMenu(fileName = "UniConsoleGenerator", menuName = "SDKTools/Console/UniConsoleGenerator")]
    public class UniConsoleGenerator : SingletonResource<UniConsoleGenerator>
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeOnLoad()
        {
			if (UniConsole.HasInstance) { return; }

			if (Debug.isDebugBuild || Instance.m_GenerateOnRelese)
            {
                if (Instance.m_GenerateEnabled)
                {
                    var target = Instance.m_Console.GetComponent<IUniConsole>();

                    if (target != null)
                    {
                        var canvas = Instantiate(Instance.m_Canvas);
                        canvas.name = Instance.m_Canvas.name;

                        var console = Instantiate(Instance.m_Console, canvas.transform);
                        console.name = Instance.m_Console.name;

                        Debug.LogWarning($"{nameof(UniConsoleGenerator)} generate {nameof(IUniConsole)} object automaticaly. If you want change this behaiviour, please check {nameof(UniConsoleGenerator)} instance. (Click this message to find the {nameof(UniConsoleGenerator)} instance)", Instance);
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
        private GameObject m_Canvas = default;

        [SerializeField]
        private GameObject m_Console = default;
    }
}