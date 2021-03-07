using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Currency Item]", menuName = "SO/DB Items/Currency Item")]
public class CurrencyItem : ScriptableObject
{
    [SerializeField] private string currencyName = "None";
    [SerializeField] private int startAmount = 0;
    [SerializeField] private Sprite sprite = null;

    public string Name => currencyName;
    public int StartAmount => startAmount;
    public Sprite Sprite => sprite;
}
