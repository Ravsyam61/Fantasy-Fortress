using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance;
    public AudioSource audioSource;

    [Header("UI Sounds")]
    public AudioClip[] clickSounds; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlayClick()
    {
        if (clickSounds.Length > 0)
        {
            int index = Random.Range(0, clickSounds.Length);
            audioSource.PlayOneShot(clickSounds[index]);
        }
    }

    public void PlayCustom(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }
}
