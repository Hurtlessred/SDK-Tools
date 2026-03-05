using UnityEngine;

namespace SDKTools.CombinedCollider
{
    public class Mover : MonoBehaviour
    {
        [SerializeField]
        private float m_Amplitude = 1.0f; // 振幅（Y軸の変動幅）

        [SerializeField]
        private float m_Frequency = 1.0f; // 周波数（1秒間の波の数）

        private float m_InitialY; // 初期Y座標

        // 最初のフレームの前に呼ばれる
        private void Start()
        {
            // 初期Y座標を保存
            m_InitialY = transform.position.y;
        }

        // フレームごとに呼ばれる
        private void Update()
        {
            // 時間に基づいてY座標をSin波で変化させる
            float newY = m_InitialY + Mathf.Sin(Time.time * m_Frequency * Mathf.PI * 2) * m_Amplitude;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }
}
