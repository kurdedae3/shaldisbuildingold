using UnityEngine;

public class ButtonSpawner : MonoBehaviour
{
    public GameObject sourceObject; // The object in the Hierarchy to copy
    public Transform targetObject; // Where it should go
    public float speed = 10f;

    // This is the function the button MUST call
    public void ClickedTheButton()
    {
        Debug.Log("Button was clicked! Starting clone...");

        if (sourceObject == null || targetObject == null)
        {
            Debug.LogError("Assign the Source and Target in the Inspector!");
            return;
        }

        // 1. Clone it
        GameObject clone = Instantiate(sourceObject);

        // 2. Turn it on
        clone.SetActive(true);

        // 3. Move it once, then stop
        StartCoroutine(MoveAndStop(clone, targetObject.position));
    }

    public System.Collections.IEnumerator MoveAndStop(GameObject obj, Vector3 destination)
    {
        while (obj != null && Vector3.Distance(obj.transform.position, destination) > 0.1f)
        {
            obj.transform.position = Vector3.MoveTowards(obj.transform.position, destination, speed * Time.deltaTime);
            yield return null;
        }
        Debug.Log("Clone reached target and stopped.");
    }
}