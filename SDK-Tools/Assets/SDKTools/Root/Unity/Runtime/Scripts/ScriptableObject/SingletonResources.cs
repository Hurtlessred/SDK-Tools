using System.Linq;
using UnityEngine;

namespace SDKTools
{
    public abstract class SingletonResource<T> : ScriptableObject where T : SingletonResource<T>
    {
        #region Static

        private static T s_Instance = null;

        public static T Instance
        {
            get
            {
                if (s_Instance != null) { return s_Instance; }

                if (TrySearchTarget(string.Empty)) { return s_Instance; }

                LogWarning();
                return null;
            }
        }

        public static bool IsExist
        {
            get { return Instance != null; }
        }

        private static bool TrySearchTarget(string name)
        {
            if (name == null) { return false; }

            var targets = Resources.LoadAll<T>(name);

            if (targets.Length > 0)
            {
                s_Instance = targets.Where(x => x.m_ResourceEnabled).OrderBy(x => x.m_Order).First();

                Log();
                return true;
            }

            return false;
        }

        #region Log

        private static bool s_WarningDone = false;

        private static void Log()
        {
            Debug.Log($"[SDKTools] {nameof(SingletonResource<T>)} is set : {typeof(T).Name}", s_Instance);
        }

        private static void LogWarning()
        {
            if (s_WarningDone) { return; }

            Debug.LogWarning($"[SDKTools] {nameof(SingletonResource<T>)} is not found : {typeof(T).Name}");

            s_WarningDone = true;
        }

        #endregion Log

        #endregion Static

        #region Instance

        [Header(nameof(SingletonResource<T>))]
        [SerializeField]
        private bool m_ResourceEnabled = true;

        [Tooltip("Those with lower values are used preferentially. Default is 10")]
        [SerializeField]
        private int m_Order = 10;

        #endregion Instance
    }
}