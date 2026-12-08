using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class SerializableDictionary<TKey, TValue>
{
    [SerializeField] private List<Item> _items = new();

    private Dictionary<TKey, TValue> _dictionary;

    public Dictionary<TKey, TValue> Dictionary
    {
        get
        {
            _dictionary ??= _items.ToDictionary(
                item => item.Key,
                item => item.Value
            );

            return _dictionary;
        }
    }

    public void Add(TKey key, TValue value)
    {
        Dictionary.Add(key, value);
        _items.Add(new(key, value));
    }

    public void Clear()
    {
        Dictionary.Clear();
        _items.Clear();
    }

    [Serializable]
    private struct Item
    {
        [SerializeField] private TKey key;
        [SerializeField] private TValue value;

        public readonly TKey Key => key;
        public readonly TValue Value => value;

        public Item(TKey key, TValue value)
        {
            this.key = key;
            this.value = value;
        }
    }
}