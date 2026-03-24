using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int capacity = 10;
    public List<Slot> slots = new List<Slot>();
    public List<ItemData> datas = new List<ItemData>();
    private int selectedSlot;
    private PlayerInputActions playerInputActions;

    [SerializeField] private Sprite emptySlotOverlay;
    [SerializeField] private Sprite selectedSlotOverlay;

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();

    }

    private void OnEnable()
    {
        playerInputActions.Player.Enable();
        playerInputActions.Player.select.performed += OnItemSwitch;
    }

    private void OnDisable()
    {
        playerInputActions.Player.select.performed -= OnItemSwitch;
        playerInputActions.Player.Disable();
    }



    public bool AddItem(ItemData _item, int amount)
    {
        foreach (var slot in slots)
        {
            if (slot.item == _item)
            {
                amount = slot.AddItem(amount);

                if (amount > 0)
                {
                    continue;
                }
                return true;
            }
        }
        foreach (var slot in slots)
        {
            if (slot.isEmpty)
            {
                slot.AddNewItem(_item, amount);
                return true;
            }
        }
        return false;
    }

    public void RemoveItem(ItemData item, int amount)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item)
            {
                if (slots[i].RemoveItem(amount))
                {
                    continue ;
                }
            }
        }
    }

    public bool HasItem(ItemData item, int amount)
    {
        int total = 0;
        foreach (var slot in slots)
        {
            if (slot.item == item)
                total += slot.amount;

            if (total >= amount)
                return true;
        }
        return false;
    }

    public void giveCoal(int amount)
    {
        AddItem(datas[0], amount);
    }
    public void giveTorch(int amount)
    {
        AddItem(datas[2], amount);
    }

    public void CraftTorch()
    {
        if (HasItem(datas[0], 1))
        {
            RemoveItem(datas[0], 1);
            AddItem(datas[2], 1);
        }
    }
    
    public void CraftTnT()
    {
        if (HasItem(datas[0], 5))
        {
            RemoveItem(datas[0], 5);
            AddItem(datas[1], 1);
        }
    }

    public ItemData SelectedItem()
    {
        if (slots[selectedSlot].isEmpty)
        {
            return null;
        }
        return slots[selectedSlot].item;
    }

    private void OnItemSwitch(InputAction.CallbackContext context)
    {
        Vector2 scrollValue = context.ReadValue<Vector2>();
        float scrollY = scrollValue.y;

        slots[selectedSlot].GetComponent<Image>().sprite = emptySlotOverlay;

        if (scrollY < 0f)
        {
            selectedSlot = (selectedSlot + 1) % capacity;
        }
        else if (scrollY > 0f)
        {
            selectedSlot--;
            if (selectedSlot < 0) selectedSlot = capacity - 1;
        }
        slots[selectedSlot].GetComponent<Image>().sprite = selectedSlotOverlay;
    }
}
