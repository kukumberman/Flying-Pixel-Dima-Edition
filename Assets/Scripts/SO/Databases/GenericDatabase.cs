using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GenericDatabase<T> : ScriptableObject where T : ScriptableObject
{
    [SerializeField] private T[] items = null;

    public T[] Items => items;
}
