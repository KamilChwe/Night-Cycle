using UnityEngine;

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

    public void playAudioOnce(AudioClip clip, Transform source, float volume, bool randomPitch)
    {
        AudioSource audioSource = Instantiate(soundObject, source);

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.spatialBlend = 1;
        if (randomPitch)
        {
            audioSource.pitch = Random.Range(0.9f, 1.0f);
        }

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }

    public void playAudioLoop(AudioClip clip, Transform source, float volume)
    {
        AudioSource audioSource = Instantiate(soundObject, source);

        audioSource.clip =clip;
        audioSource.volume = volume;
        audioSource.spatialBlend = 1;

        audioSource.Play();
    }

    public void deleteAudio()
    {
        GameObject audioSource = GameObject.Find("SFXObject(Clone)");
        if (audioSource != null)
        {
            Destroy(audioSource.gameObject);
        }
    }
}
