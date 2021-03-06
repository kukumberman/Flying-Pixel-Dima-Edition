using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Skin Item]", menuName = "SO/DB Items/Skin Item")]
public class SkinItem : UniqueItem
{
    [Header("Skin Item")]
    [SerializeField] private bool isUnlockedByDefault = false;
    [SerializeField] private int price = 0; //to do
    [SerializeField] private Sprite sprite = null;

    public bool IsUnlockedByDefault => isUnlockedByDefault;
    public int Price => price;
    public Sprite Sprite => Sprite;
}
