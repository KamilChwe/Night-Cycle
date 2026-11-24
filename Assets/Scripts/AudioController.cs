using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{
    public static AudioController instance;

    [SerializeField] private AudioSource soundObject;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public void playAudio(AudioClip clip, Transform source, float volume)
    {
        AudioSource audioSource = Instantiate(soundObject, source.position, Quaternion.identity);

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = Random.Range(0.8f, 1.0f);

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }
}
