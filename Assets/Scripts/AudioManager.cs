
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private AudioSource source;
    private static AudioManager instance;
    void Awake()
    {
        print(gameObject.name);
        if (instance == null)
            instance = this;
        source = GetComponent<AudioSource>();
    }
    public void PlayOneShot(AudioClip clip, float scale = 0.7f)
    {
        source.PlayOneShot(clip, scale);
    }
    public static AudioManager Instance()
    {
        return instance;
    }
    public void OnDestroy()
    {
        instance = null;
    }
    public void PauseMusic()
    {
        source.Pause();
    }
    public void ContinueMusic()
    {
        source.Play();
    }
}
