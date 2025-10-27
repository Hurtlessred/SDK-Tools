using System;
using UnityEngine;
using UnityEngine.UI;

namespace SDKTools.Develop
{
    [Serializable]
    public class UniConsoleScrollItemCommon : MonoBehaviour
    {
        #region Inspector

        [SerializeField]
        private Text m_MessageNameText = default;

        [SerializeField]
        private Button m_DeleteButton = default;

        #endregion Inspector

        public void Initialize(string name, IUniConsoleItem item)
        {
            m_MessageNameText.text = name;

            m_DeleteButton.onClick.AddListener(() => item.Dispose());
        }
    }
}