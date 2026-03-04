using UnityEngine;

namespace SDKTools
{
    public interface IHasGameObject
    {
        GameObject gameObject { get; }
    }

    public interface IHasTransform
    {
        Transform transform { get; }
    }

    /// <summary>
    /// Super interface for referring Unity's implementation from interface
    /// </summary>
    public interface IMonoBehaviour : IHasGameObject, IHasTransform
    {
    }
}