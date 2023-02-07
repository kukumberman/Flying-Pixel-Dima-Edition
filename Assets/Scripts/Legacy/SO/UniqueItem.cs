using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class UniqueItem : ScriptableObject
{
    [Header("Unique Item")]
    [SerializeField] private string id = "None";

    public string Id => id;
}
