using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yggdrasill.Draw
{
    [CreateAssetMenu(fileName = "UniDrawResources", menuName = "Yggdrasill/Draw/UniDrawResources")]
    public class UniDrawResources : SingletonResource<UniDrawResources> 
	{
        #region Inspector

        [Header(nameof(UniDrawResources))]
        [SerializeField]
        private Material m_DefaultMaterial = default;

        public Material DefaultMaterial => m_DefaultMaterial;

        [SerializeField]
        private Mesh m_Sphere = default;

        public Mesh Sphere => m_Sphere;

        [SerializeField]
        private Mesh m_Cube = default;

        public Mesh Cube => m_Cube;

        #endregion Inspector
    }
}
