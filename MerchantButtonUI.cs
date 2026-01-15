using UnityEngine;
using UnityEngine.UI;

public class MerchantButtonUI : MonoBehaviour
{
    public static MerchantButtonUI Instance;

    public GameObject merchantButton;
    public Button openShopButton;

    private bool merchantAvailable = false; // Cek merchant status

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        merchantButton.SetActive(false);
        openShopButton.onClick.AddListener(OnMerchantClicked);
    }

    public void ShowButton()
    {
        merchantAvailable = true;
        merchantButton.SetActive(true);
    }

    void OnMerchantClicked()
    {
        int currentDay = DayManager.Instance.currentDay;
        MerchantUI.Instance.OpenShop(currentDay);
        // Jangan hilangkan tombol di sini
    }

    /// <summary>
    /// Panggil fungsi ini setelah Start Day selesai.
    /// </summary>
    public void HideButtonAfterStart()
    {
        if (merchantAvailable)
        {
            merchantButton.SetActive(false);
            merchantAvailable = false;
        }
    }
}
