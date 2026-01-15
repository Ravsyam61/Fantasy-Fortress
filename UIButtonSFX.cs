using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSFX : MonoBehaviour
{
    public AudioClip customClip; 

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (UIAudioManager.Instance != null)
            {
                if (customClip != null)
                    UIAudioManager.Instance.PlayCustom(customClip);
                else
                    UIAudioManager.Instance.PlayClick(); // Default
            }
        });
    }
}
