using UnityEngine;

public class GridSlotHighlight : MonoBehaviour
{
    private SpriteRenderer sr;
    public Color defaultColor = new Color(0, 1, 0, 0.3f); // Hijau transparan
    public Color highlightColor = new Color(0, 1, 0, 0.7f); // Lebih terang

    [HideInInspector] public bool isOccupied = false;
    [HideInInspector] public Unit currentHero; // Hero yang ditempatkan di slot ini

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = defaultColor;
    }

    public void Highlight(bool isActive)
    {
        sr.color = isActive ? highlightColor : defaultColor;
    }

    public void SetHero(Unit hero)
    {
        currentHero = hero;
        isOccupied = hero != null;
    }
}
