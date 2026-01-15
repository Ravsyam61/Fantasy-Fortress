using UnityEngine;

public class DeployUIManager : MonoBehaviour
{
    public static DeployUIManager Instance;

    [Header("Deploy UI")]
    public GameObject deployPanel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        deployPanel.SetActive(false); 
    }

    public void ShowDeployUI()
    {
        deployPanel.SetActive(true);
    }

    
    public void ToggleDeployUI()
    {
        if (deployPanel.activeSelf)
            deployPanel.SetActive(false);
        else
            deployPanel.SetActive(true);
    }
}
