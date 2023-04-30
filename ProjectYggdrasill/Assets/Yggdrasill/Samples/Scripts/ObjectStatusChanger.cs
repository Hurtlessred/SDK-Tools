using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectStatusChanger : MonoBehaviour
{
    [SerializeField]
    private KeyCode m_KeyCode = default;

    [SerializeField]
    private UIBehaviour m_UIBehaviour = default;

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(m_KeyCode))
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
        else if (Input.GetKeyDown(m_KeyCode))
        {
            m_UIBehaviour.enabled = !m_UIBehaviour.enabled;
        }
    }
}
