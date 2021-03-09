using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Skin Item]", menuName = "SO/DB Items/Skin Item")]
public class SkinItem : PaidItem
{
    [Header("Skin Item")]
    [SerializeField] private bool isUnlockedByDefault = false;
    [SerializeField, ShowSprite] private Sprite sprite = null;

    public bool IsUnlockedByDefault => isUnlockedByDefault;
    public Sprite Sprite => Sprite;
}
