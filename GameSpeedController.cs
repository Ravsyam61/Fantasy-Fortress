using UnityEngine;
using UnityEngine.UI;

public class GameSpeedController : MonoBehaviour
{
    public Button speedButton;
    private bool isFast = false;

    void Start()
    {
        speedButton.onClick.AddListener(ToggleSpeed);
    }

    void ToggleSpeed()
    {
        isFast = !isFast;
        Time.timeScale = isFast ? 2f : 1f;
        Debug.Log("Game Speed: " + Time.timeScale + "x");
    }
}
