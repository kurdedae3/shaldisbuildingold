using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using System.Collections;

public class HappyHolidaysScript : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip itemSound;

    private void Start()
    {
        this.agent = base.GetComponent<NavMeshAgent>(); // Define the AI Agent
        this.Wander(); // Start wandering
    }

    private void Update()
    {
        if (this.coolDown > 0f)
        {
            this.coolDown -= 1f * Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        this.db = false;
        if (this.agent.velocity.magnitude <= 1f & this.coolDown <= 0f)
        {
            this.Wander(); // Just wander
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsAvailable == false)
        {
            return;
        }

        if (other.transform.tag == "Player") // If touching the player
        {
            int id = Mathf.RoundToInt(UnityEngine.Random.Range(1f, 9f));
            this.gc.CollectItem(id);
            print("hi it works");
            StartCoroutine(StartCooldown());
            PlayItemSound();
        }
    }

    private void Wander()
    {
        this.wanderer.GetNewTarget(); // Get a new target on the map
        this.agent.SetDestination(this.wanderTarget.position); // Set its destination to position of the wanderTarget
        this.coolDown = 1f;
    }

    private void TargetPlayer()
    {
        this.agent.SetDestination(this.player.position); // Set its destination to the player
        this.coolDown = 1f;
    }

    public IEnumerator StartCooldown()
    {
        IsAvailable = false;
        yield return new WaitForSeconds(CooldownDuration);
        IsAvailable = true;
    }

    private void PlayItemSound()
    {
        if (audioSource != null && itemSound != null)
        {
            audioSource.PlayOneShot(itemSound);
        }
    }

    public bool db;
    public Transform player;
    public Transform wanderTarget;
    public AILocationSelectorScript wanderer;
    public float coolDown;
    private NavMeshAgent agent;
    public GameControllerScript gc;
    public float CooldownDuration = 40f;
    public bool IsAvailable = true;
}