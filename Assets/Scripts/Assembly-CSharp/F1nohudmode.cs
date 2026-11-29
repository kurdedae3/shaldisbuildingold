using UnityEngine;

public class F1nohudmode : MonoBehaviour
{
    public GameObject targetObject;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            if (targetObject != null)
            {
                bool currentState = targetObject.activeSelf;
                targetObject.SetActive(!currentState);
            }
        }
    }
}