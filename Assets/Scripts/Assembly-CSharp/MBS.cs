using UnityEngine;

public class MBS : MonoBehaviour
{
    private Camera m_Camera;

    private void Start()
    {
        m_Camera = Camera.main;
    }

    private void LateUpdate()
    {
        base.transform.LookAt(base.transform.position + m_Camera.transform.rotation * Vector3.forward);
        base.transform.rotation *= Quaternion.Euler(Random.Range(0, 60), Random.Range(0, 60), 0f);
    }
}
