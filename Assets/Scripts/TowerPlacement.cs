
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlacement : MonoBehaviour
{
    public GameObject towerPrefab;
    public LayerMask groundLayer;

    private bool placingTower = false;

    public void SelectTowerButton()
    {
        if (towerPrefab == null)
        {
            return;
        }

        placingTower = true;
    }

    void Update()
    {
        if (!placingTower)
            return;

        if (Pointer.current == null)
            return;

        if (!Pointer.current.press.wasPressedThisFrame)
            return;


        Vector2 pointerPosition =
            Pointer.current.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(pointerPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        {

            GameObject tower = Instantiate(
                towerPrefab,
                hit.point,
                Quaternion.identity
            );

            placingTower = false;
        }
    }
}
