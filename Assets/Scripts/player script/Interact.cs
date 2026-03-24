using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    private PlayerInputActions inputActions;
    [SerializeField] private Camera camera;
    [SerializeField] private Inventory inventory;
    CursorManager cursor;

    void Awake()
    {
        inputActions = new PlayerInputActions();
        cursor = CursorManager.Instance;
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.Interact.performed += PickUp;
        inputActions.Player.place.performed += PlaceItem;
    }
    private void OnDisable()
    {
        inputActions.Player.Interact.performed -= PickUp;
        inputActions.Player.place.performed -= PlaceItem;

        inputActions.Player.Disable();
    }

    private void PickUp(InputAction.CallbackContext context)
    {
        if (!cursor.IsLocked())
        {
            return;
        }
        RaycastHit hit;

        if (Physics.Raycast(transform.position, camera.transform.forward, out hit, 2))
        {
            if (hit.collider.CompareTag("Coal"))
            {
                inventory.giveCoal(1);
                DestroyImmediate(hit.collider.gameObject.transform.parent.gameObject);
                return;
            }
            if (hit.collider.CompareTag("Torch"))
            {
                inventory.giveTorch(1);
                DestroyImmediate(hit.transform.gameObject);
                return;
            }
            if (hit.collider.CompareTag("Barricade") & inventory.HasItem(inventory.datas[1], 1))
            {
                DestroyImmediate(hit.collider.gameObject);
                inventory.RemoveItem(inventory.datas[1], 1);
                return;
            }
        }
    }

    private void PlaceItem(InputAction.CallbackContext context)
    {
        if (!cursor.IsLocked())
        {
            return;
        }

        ItemData item = inventory.SelectedItem();
        if (item == null || item.name == "tnt") return;

        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 2f))
        {
            Vector3 normal = hit.normal;

            Quaternion rot = Quaternion.LookRotation(normal) * Quaternion.Euler(90, 0, 0);

            Vector3 spawnPos = hit.point + normal * 0.01f;

            Instantiate(item.prefab, spawnPos, rot);

            inventory.RemoveItem(item, 1);
        }
    }
}

