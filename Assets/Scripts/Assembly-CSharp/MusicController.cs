//not mine found it on some discord server
using UnityEngine;

public class MusicController : MonoBehaviour
{
    public AudioSource source;
    public AudioClip firstLoop;
    public AudioClip intro;
    public AudioClip secondLoop;

    public bool conditionMet = false;
    
    private bool introPlaying = false;
    private bool secondLoopStarted = false;

    void Start()
    {
        source.clip = firstLoop;
        source.loop = true;
        source.Play();
    }

    void Update()
    {
        if (conditionMet && !introPlaying && !secondLoopStarted)
        {
            source.Stop();
            source.clip = intro;
            source.loop = false;
            source.Play();
            introPlaying = true;
        }

        if (introPlaying && !source.isPlaying)
        {
            source.clip = secondLoop;
            source.loop = true;
            source.Play();
            introPlaying = false;
            secondLoopStarted = true;
        }
    }
}