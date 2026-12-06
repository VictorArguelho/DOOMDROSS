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
            _dictionary ??= _items.ToDictionary(item => item.Key, item => item.Value);
            return _dictionary;
        }
    }

    [Serializable]
    private struct Item
    {
        [SerializeField] private TKey key;
        [SerializeField] private TValue value;

        public readonly TKey Key => key;
        public readonly TValue Value => value;
    }
}