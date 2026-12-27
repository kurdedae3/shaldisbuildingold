using UnityEngine;

public class HandSwayScript : MonoBehaviour
{
    private void Start()
    {
        this.originalRotation = base.transform.localRotation;
    }

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        Quaternion swayrot = Quaternion.Euler(
            mouseY * this.swaylicz,
            -mouseX * this.swaylicz,
            -mouseX * this.swaylicz
        );
            base.transform.localRotation = Quaternion.Lerp(
            base.transform.localRotation,
            this.originalRotation * swayrot,
            this.smoothshit * Time.deltaTime
        );
    } // i do not know who wrote this script i just found it sitting on my hdd that has speed of 7,2k rpm and is 1TB

    public float swaylicz;
    public float smoothshit;
    private Quaternion originalRotation;
}