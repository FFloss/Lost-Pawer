
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class TowerPlacement : MonoBehaviour
{
    [System.Serializable]
    public class TowerOption
    {
        public GameObject prefab;
        public int cost;
        public int placeLimit;
    }

    [Header("Tower Shop")]
    public TowerOption[] towerOptions = new TowerOption[3];

    [Header("Placement")]
    public LayerMask groundLayer;
    public LayerMask towerLayer;

    [Header("Placement Restrictions")]
    public LayerMask blockedPlacementLayer;
    public float placementCheckRadius = 0.8f;

    [Header("Tower UI")]
    public GameObject towerActionPanel;
    public TMP_Text tierText;

    private bool placingTower = false;
    private int selectedTowerIndex = -1;

    private Tower selectedTower;
    public TMP_Text upgradeCostText;

    void Start()
    {
        towerActionPanel.SetActive(false);
    }

    public void SelectTower1()
    {
        SelectTower(0);
    }

    public void SelectTower2()
    {
        SelectTower(1);
    }

    public void SelectTower3()
    {
        SelectTower(2);
    }

    public void SelectTower(int index)
    {
        if (index < 0 || index >= towerOptions.Length)
            return;

        TowerOption option = towerOptions[index];

        if (option.prefab == null)
            return;

        if (CountTowers(index) >= option.placeLimit)
        {
            Debug.Log("Tower limit reached!");
            return;
        }

        if (GoldManager.Instance == null ||
            GoldManager.Instance.gold < option.cost)
        {
            Debug.Log("Not enough gold!");
            return;
        }

        HideTowerUI();

        placingTower = true;
        selectedTowerIndex = index;
    }


    bool IsValidPlacement(Vector3 position)
    {
        Vector3 checkPosition =
            position + Vector3.up * 0.5f;

        Collider[] obstacles = Physics.OverlapSphere(
            checkPosition,
            placementCheckRadius,
            blockedPlacementLayer,
            QueryTriggerInteraction.Collide
        );

        return obstacles.Length == 0;
    }

    void Update()
    {
        if (Pointer.current == null)
            return;

        if (!Pointer.current.press.wasPressedThisFrame)
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        if (Camera.main == null)
            return;

        Ray ray = Camera.main.ScreenPointToRay(
            Pointer.current.position.ReadValue()
        );

        if (placingTower)
        {
            PlaceTower(ray);
        }
        else
        {
            SelectPlacedTower(ray);
        }
    }

    void PlaceTower(Ray ray)
    {
        if (!Physics.Raycast(ray, out RaycastHit hit,
            1000f, groundLayer))
            return;

        TowerOption option = towerOptions[selectedTowerIndex];

        if (!IsValidPlacement(hit.point))
        {
            Debug.Log("Cannot place tower on enemy path!");
            return;
        }

        if (CountTowers(selectedTowerIndex) >= option.placeLimit)
            return;

        if (!GoldManager.Instance.SpendGold(option.cost))
            return;

        GameObject newTower = Instantiate(
            option.prefab,
            hit.point,
            Quaternion.identity
        );

        Tower tower = newTower.GetComponent<Tower>();

        if (tower != null)
        {
            tower.towerTypeId = selectedTowerIndex;
            tower.SetPurchaseCost(option.cost);
        }
        placingTower = false;

        HideTowerUI();


    }

    void SelectPlacedTower(Ray ray)
    {
        RaycastHit[] hits = Physics.RaycastAll(ray, 1000f);

        System.Array.Sort(hits, (a, b) =>
            a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            Tower tower =
                hit.collider.GetComponentInParent<Tower>();

            if (tower != null)
            {
                SelectTowerObject(tower);
                return;
            }
        }

        HideTowerUI();
    }


    void SelectTowerObject(Tower tower)
    {
        if (selectedTower != null)
            selectedTower.ShowRange(false);

        selectedTower = tower;

        selectedTower.ShowRange(true);

        // Show the action panel
        towerActionPanel.SetActive(true);

        UpdateTowerUI();

        Debug.Log("Tower selected!");
    }


    void UpdateTowerUI()
    {
        if (selectedTower == null)
            return;

        if (tierText != null)
        {
            tierText.text =
                "Tier " + selectedTower.currentTier +
                " / " + selectedTower.maxTier;
        }

        if (upgradeCostText != null)
        {
            if (selectedTower.currentTier >= selectedTower.maxTier)
            {
                upgradeCostText.text = "MAX TIER";
            }
            else
            {
                upgradeCostText.text =+
                    selectedTower.GetNextUpgradeCost() +
                    " Gold";
            }
        }
    }


    public void UpgradeSelectedTower()
    {
        if (selectedTower == null)
            return;

        selectedTower.Upgrade();

        UpdateTowerUI();
    }

    public void SellSelectedTower()
    {
        if (selectedTower == null)
            return;

        Tower towerToSell = selectedTower;

        towerToSell.ShowRange(false);

        selectedTower = null;

        HideTowerUI();

        towerToSell.Sell();
    }

    void HideTowerUI()
    {
        if (selectedTower != null)
            selectedTower.ShowRange(false);

        selectedTower = null;

        if (towerActionPanel != null)
            towerActionPanel.SetActive(false);
    }

    int CountTowers(int typeId)
    {
        Tower[] allTowers = FindObjectsOfType<Tower>();

        int count = 0;

        foreach (Tower tower in allTowers)
        {
            if (tower.towerTypeId == typeId)
                count++;
        }

        return count;
    }
}
