using System;
using System.Collections.Generic;
using System.Linq;

public class Inventory
{
    private readonly List<Item> _items = new List<Item>();
    private readonly int _maxSize;

    public Inventory(int size)
    {
        _maxSize = size;
    }

    public Item this[int position] => _items[position];
    
    public int Count => _items.Count;
    public bool IsFull => _items.Count >= _maxSize;

    public bool AddNewItem(Item newItem)
    {
        if (_items.Contains(newItem) || _items.Count >= _maxSize)
            return false;

        _items.Add(newItem);
        return true;
    }

    public bool RemoveItemFromPos(int position)
    {
        if (position < 0 || position >= _items.Count)
            return false;

        _items.RemoveAt(position);
        return true;
    }

    public bool RemoveItem(Item item)
    {
        return _items.Remove(item);
    }

    public double TotalWeight()
    {
        return _items.Sum(x => x.Weight);
    }

    public List<Item> GetAllItems()
    {
        return new List<Item>(_items);
    }

    public void Clear()
    {
        _items.Clear();
    }
}