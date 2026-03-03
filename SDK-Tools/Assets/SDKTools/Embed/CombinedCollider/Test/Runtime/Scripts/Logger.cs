using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SDKTools.CombinedCollider.Test
{
    public class Logger : MonoBehaviour
    {
        public void LogOnCollisionEnter(CombinedCollider cc)
        {
            Debug.Log($"{cc.name} CollisionEnter {name}");
        }

        public void LogOnCollisionStay(CombinedCollider cc)
        {
            Debug.Log($"{cc.name} CollisionStay {name}");
        }

        public void LogOnCollisionExit(CombinedCollider cc)
        {
            Debug.Log($"{cc.name} CollisionExit {name}");
        }

        public void LogOnTrigerEnter(ColliderStatus status)
        {
            Debug.Log($"{status.name} TrigerEnter {name}");
        }

        public void LogOnTrigerStay(ColliderStatus status)
        {
            Debug.Log($"{status.name} TrigerStay {name}");
        }

        public void LogOnTrigerExit(ColliderStatus status)
        {
            Debug.Log($"{status.name} TrigerExit {name}");
        }

        public void LogOnTrigerEnter(Collider collider)
        {
            Debug.Log($"{collider.name} TrigerEnter {name}");
        }

        public void LogOnTrigerStay(Collider collider)
        {
            Debug.Log($"{collider.name} TrigerStay {name}");
        }

        public void LogOnTrigerExit(Collider collider)
        {
            Debug.Log($"{collider.name} TrigerExit {name}");
        }
    }
}
