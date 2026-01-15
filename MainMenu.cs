using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject optionsPanel;

    private void Start()
    {
        // Pastikan main menu aktif di awal
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }

    // Fungsi untuk memulai game
    public void PlayGame(string sceneName)
    {
        // Ganti ke scene game (pastikan sudah ditambahkan di Build Settings)
        SceneManager.LoadScene(sceneName);
    }

    // Fungsi untuk membuka panel options
    public void OpenOptions()
    {
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }

    // Fungsi untuk kembali ke main menu
    public void BackToMenu()
    {
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }

    // Fungsi untuk keluar dari game
    public void QuitGame()
    {
        Debug.Log("Keluar dari game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Hanya untuk editor
#endif
    }
}
