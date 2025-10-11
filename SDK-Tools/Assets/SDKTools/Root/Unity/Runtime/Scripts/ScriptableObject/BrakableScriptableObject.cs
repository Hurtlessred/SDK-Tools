using UnityEngine;

namespace SDKTools
{
    public abstract class BrakableScriptableObject<T> : ScriptableObject, IBrakable
    {
        #region IBrakable

        string IBrakable.name => typeof(T).Name;

        public abstract void OnBrake();

        #endregion
    }
}