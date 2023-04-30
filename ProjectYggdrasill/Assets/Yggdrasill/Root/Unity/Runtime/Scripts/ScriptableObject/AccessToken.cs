using System.Collections;
using System.Collections.Generic;
using System.Security;
using UnityCipher;
using UnityEngine;

namespace Yggdrasill
{
    [CreateAssetMenu(fileName = "AccessToken", menuName = "Yggdrasill/AccessToken")]
    public class AccessToken : ScriptableObject
    {
        #region Inspector

        [SerializeField]
        private string m_EncryptedID = default;

        [SerializeField]
        private string m_EncryptedKey = default;

        #endregion

#if UNITY_EDITOR

        public void SetID(string id, string password)
        {
            m_EncryptedID = RijndaelEncryption.Encrypt(id, password);

            UnityEditor.EditorUtility.SetDirty(this);
        }

        public void  SetKey(string key, string password)
        {
            m_EncryptedKey = RijndaelEncryption.Encrypt(key, password);

            UnityEditor.EditorUtility.SetDirty(this);
        }

#endif

        public string DecrypteID(string password)
        {
            if (string.IsNullOrEmpty(m_EncryptedID))
            {
                Debug.LogWarning($"AccessToken [{name}] : EncryptedID is null or empty");
                return string.Empty;
            }

            return RijndaelEncryption.Decrypt(m_EncryptedID, password);
        }

        public string DecrypteKey(string password)
        {
            if (string.IsNullOrEmpty(m_EncryptedKey))
            {
                Debug.LogWarning($"AccessToken [{name}] : EncryptedKey is null or empty");
                return string.Empty;
            }

            return RijndaelEncryption.Decrypt(m_EncryptedKey, password);
        }
    }
}
