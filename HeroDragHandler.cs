using UnityEngine;
using UnityEngine.EventSystems;

public class HeroDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Hero Info")]
    public HeroRuntime heroData;
    public GameObject deployGrid;
    public Transform heroParent;
    public GameObject heroPrefab;

    private GameObject ghostHero;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (heroData == null || heroData.baseData.heroPrefab == null)
        {
            Debug.LogWarning("HeroRuntime atau prefab belum diassign!");
            return;
        }

        if (!PlayerArmyManager.Instance.CanDeploy()) return;

        deployGrid.SetActive(true);

        // Gunakan prefab dari heroData
        GameObject prefab = heroPrefab != null ? heroPrefab : heroData.baseData.heroPrefab;
        ghostHero = Instantiate(prefab);

        // Hilangkan komponen yang tidak perlu
        foreach (var comp in ghostHero.GetComponentsInChildren<MonoBehaviour>())
        {
            Destroy(comp);
        }
        foreach (var col in ghostHero.GetComponentsInChildren<Collider2D>())
        {
            Destroy(col);
        }

        // Atur transparansi ghost
        SpriteRenderer[] renderers = ghostHero.GetComponentsInChildren<SpriteRenderer>();
        foreach (var renderer in renderers)
        {
            Color c = renderer.color;
            c.a = 0.5f; // Set transparansi 50%
            renderer.color = c;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghostHero == null) return;

        Vector3 pos = Camera.main.ScreenToWorldPoint(eventData.position);
        pos.z = 0;
        ghostHero.transform.position = pos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ghostHero != null) Destroy(ghostHero);

        Vector3 pos = Camera.main.ScreenToWorldPoint(eventData.position);
        pos.z = 0;
        Collider2D hit = Physics2D.OverlapPoint(pos);

        if (hit != null && hit.CompareTag("GridSlot"))
        {
            GridSlotHighlight slot = hit.GetComponent<GridSlotHighlight>();

            if (slot != null && !slot.isOccupied)
            {
                GameObject prefab = heroPrefab != null ? heroPrefab : heroData.baseData.heroPrefab;
                GameObject heroObj = Instantiate(prefab, hit.transform.position, Quaternion.identity, heroParent);

                Unit unit = heroObj.GetComponent<Unit>();
                if (unit != null)
                {
                    unit.Initialize(heroData);
                    unit.AssignSlot(slot); // Simpan referensi slot di hero
                }

                slot.SetHero(unit); // Tandai slot terisi
                PlayerArmyManager.Instance.AddHeroToArmy(heroData);

                Debug.Log($"Hero {heroData.baseData.heroName} ditempatkan di {hit.name}");
            }
            else
            {
                Debug.Log("⚠ Slot sudah terisi!");
            }
        }

        deployGrid.SetActive(false);
    }
}
