using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AlarmClockScript : MonoBehaviour
{
	private void Awake()
	{
		mainCamera = Camera.main;
	}

	private void Start()
	{
		switchDistance = 10;
		player = FindObjectOfType<PlayerScript>().transform;
		timeLeft = 30f;
		lifeSpan = 35f;
		clockSprite = GetComponent<SpriteRenderer>();
		clockSprite.sprite = sprites[1];
		timeSet = 1;
	}

	private void ChangeTime()
	{
		audioDevice.PlayOneShot(switchSound);
		timeSet++;
		if (timeSet > 3)
		{
			timeSet = 0;
		}

		timeLeft = timeSet switch
		{
			0 => 15f,
			1 => 30f,
			2 => 45f,
			3 => 60f,
			_ => timeLeft
		};
		lifeSpan = timeSet switch
		{
			0 => 20f,
			1 => 35f,
			2 => 50f,
			3 => 65f,
			_ => timeLeft
		};
		clockSprite.sprite = sprites[timeSet];
	}

	private void Update()
	{
		if (timeLeft >= 0f)
		{
			timeLeft -= Time.deltaTime;
		}
		else if (!rang)
		{
			Alarm();
		}

		if (lifeSpan >= 0f)
		{
			lifeSpan -= Time.deltaTime;
		}
		else
		{
			Destroy(gameObject, 0f);
		}

		var ray = mainCamera.ScreenPointToRay(screenCenter);
		if (Input.GetMouseButtonDown(0)
			&& Vector3.Distance(player.position, transform.position) < switchDistance
			&& Physics.Raycast(ray, out var raycastHit)
			&& raycastHit.transform == transform)
		{
			ChangeTime();
		}
	}

	private void Alarm()
	{
		rang = true;
		if (baldi.isActiveAndEnabled)
			baldi.Hear(transform.position, 10f);
		audioDevice.clip = ring;
		audioDevice.loop = false;
		audioDevice.Play();
	}

	[SerializeField]
	private float timeLeft;
	[SerializeField]
	private Sprite[] sprites;
	[SerializeField]
	private AudioClip switchSound;
	private float lifeSpan;
	private bool rang;
	public BaldiScript baldi;
	public AudioClip ring;
	public AudioSource audioDevice;
	private int timeSet;
	private SpriteRenderer clockSprite;
	private float switchDistance;
	private Transform player;
	private Camera mainCamera;
	private readonly Vector3 screenCenter
		= new Vector3 (Screen.width / 2, Screen.height / 2);
}