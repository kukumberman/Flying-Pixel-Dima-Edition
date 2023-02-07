using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Storage : MonoBehaviour
{
    [SerializeField] private CurrencyDatabase currencyDatabase = null;
    [SerializeField] private SkinDatabase skinDatabase = null;

    public CurrencyDatabase CurrencyDatabase => currencyDatabase;
    public SkinDatabase SkinDatabase => skinDatabase;
}
