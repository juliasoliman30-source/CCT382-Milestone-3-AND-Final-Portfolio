using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundOnEvent : MonoBehaviour
{
    public GameEventSO gameEvent;
    public AudioClip clip;
    public float minPitch = 0.9f;
    public float maxPitch = 1.1f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        gameEvent.OnRaised += Play;
    }

    private void OnDisable()
    {
        gameEvent.OnRaised -= Play;
    }

    private void Play()
    {
        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(clip);
    }
}
