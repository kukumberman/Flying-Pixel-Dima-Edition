using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Storage : MonoBehaviour
{
    [SerializeField] private CurrencyDatabase currencyDatabase = null;

    public CurrencyDatabase CurrencyDatabase => currencyDatabase;
}
