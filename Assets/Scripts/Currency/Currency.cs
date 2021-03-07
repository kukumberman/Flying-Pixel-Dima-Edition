using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Currency
{
    [SerializeField] private List<CurrencyEntity> currencies = new List<CurrencyEntity>();

    public bool GetCurrency(string name, out CurrencyEntity entity)
    {
        entity = currencies.Find(e => e.Name == name);

        return entity != null;
    }

    public void Add(CurrencyEntity currencyEntity)
    {
        currencies.Add(currencyEntity);
    }
}
