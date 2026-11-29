using UnityEngine;

public class Cocaine : MonoBehaviour
{
	public float positionShake = 0.2f;

	public float rotationShake = 15f;

	private Camera m_Camera;

	private Vector3 baseLocalPos;

	private void Start()
	{
		m_Camera = Camera.main;
		baseLocalPos = base.transform.localPosition;
	}

	private void LateUpdate()
	{
		base.transform.LookAt(base.transform.position + m_Camera.transform.rotation * Vector3.forward);
		Vector3 vector = new Vector3(Random.Range(0f - positionShake, positionShake), Random.Range(0f - positionShake, positionShake), Random.Range(0f - positionShake, positionShake));
		base.transform.localPosition = baseLocalPos + vector;
		base.transform.Rotate(Random.Range(0f - rotationShake, rotationShake), Random.Range(0f - rotationShake, rotationShake), Random.Range(0f - rotationShake, rotationShake));
	}

	private void OnDisable()
	{
		base.transform.localPosition = baseLocalPos;
		base.transform.localRotation = Quaternion.identity;
	}
}
