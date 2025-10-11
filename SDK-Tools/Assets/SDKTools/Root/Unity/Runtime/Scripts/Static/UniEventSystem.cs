using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools
{
    public sealed class UniEventSystem : AccessibleObjectAccessor<IUniEventSystem>
    {
        private static bool m_Loged = false;

        private readonly static List<RaycastResult> m_BlankList = new List<RaycastResult>();

        public static IReadOnlyList<RaycastResult> UpdateRaycastData()
        {
            if (!IsValid)
            {
                if (!m_Loged)
                {
                    m_Loged = true;
                    Debug.LogError($"UniEventSystem not exist");
                }

                return m_BlankList;
            }

            return Instance.UpdateRaycastData();
        }

        public static bool CheckCursolPositionIsInside()
        {
            if (!IsValid)
            {
                if (!m_Loged)
                {
                    m_Loged = true;
                    Debug.LogError($"UniEventSystem not exist");
                }

                return false;
            }

            return Instance.CheckCursolPositionIsInside();
        }
    }
}