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
        if (!GetCurrency(currencyEntity.Name, out var temp))
        {
            currencies.Add(currencyEntity);
        }
        else
        {
            Debug.LogWarning($"Wallet already contains [{currencyEntity.Name}]");
        }
    }

    public void Clear()
    {
        currencies.Clear();
    }
}
