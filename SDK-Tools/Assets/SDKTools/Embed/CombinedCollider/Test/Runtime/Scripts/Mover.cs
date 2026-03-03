using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField]
    private float amplitude = 1.0f; // 振幅（Y軸の変動範囲）

    [SerializeField]
    private float frequency = 1.0f; // 周波数（1秒間の波の数）

    private float initialY; // 初期のY座標

    // Start is called before the first frame update
    void Start()
    {
        // 初期Y座標を保存
        initialY = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        // 時間に基づいてY座標をSin波で変化させる
        float newY = initialY + Mathf.Sin(Time.time * frequency * Mathf.PI * 2) * amplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
