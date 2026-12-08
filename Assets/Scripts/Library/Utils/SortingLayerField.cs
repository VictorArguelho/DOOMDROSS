using System;
using UnityEngine;

[Serializable]
public struct SortingLayerField
{
    [SerializeField] private int _id;

    public int ID => _id;
    public string Name => SortingLayer.IDToName(_id);

    public static implicit operator int(SortingLayerField field)
    {
        return field._id;
    }
}