using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaidItem : UniqueItem
{
    [Header("Paid Item")]
    [SerializeField] private CurrencyEntity price = null;

    public CurrencyEntity Price => price;
}
