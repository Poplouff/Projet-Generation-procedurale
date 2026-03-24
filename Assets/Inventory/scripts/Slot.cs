using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;


public class Slot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Image img;
    [SerializeField] private ItemData empty;
    public ItemData item;
    public int amount;
    public bool isEmpty;

    private void Awake()
    {
        isEmpty = true;
        item = empty;
    }

    private void Start()
    {
        UpdateSlot();
    }

    public int AddNewItem(ItemData _item, int _amount)
    {
        isEmpty = false;
        if (_amount <= _item.maxStack)
        {
            item = _item;
            amount = _amount;
            UpdateSlot();
            return 0;
        }
        else
        {
            item = _item;
            amount = item.maxStack;
            UpdateSlot();
            return _amount - amount;
        }
    }

    public int AddItem(int _amount)
    {
        if (item.maxStack > amount + _amount)
        {
            amount += _amount;
            UpdateSlot();
            return 0;
        }
        else
        {
            amount = item.maxStack;
            UpdateSlot();
            return amount + _amount - item.maxStack;
        }
    }

    public bool RemoveItem(int _amount)
    {
        amount -= _amount;
        UpdateSlot();
        return true;
    }

    public void UpdateSlot()
    {
        if(amount == 0)
        {
            item = empty;
            isEmpty = true;
            UpdateImg(empty);
            UpdateTxt(amount);
        }

        UpdateImg(item);
        UpdateTxt(amount);
    }

    private void UpdateImg(ItemData _item)
    {
        img.sprite = _item.icon;
    }
    private void UpdateTxt(int number)
    {
        if (amount == 0)
        {
            text.text = string.Empty;
        }
        text.text = number.ToString();
    }
}
