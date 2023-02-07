using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Currency
{
    [SerializeField] private List<CurrencyEntity> currencies = new List<CurrencyEntity>();

    public int Count => currencies.Count;

    public bool GetCurrency(int index, out CurrencyEntity entity)
    {
        entity = null;

        if (index >= 0 && index < Count)
        {
            entity = currencies[index];

            return true;
        }
        else
        {
            return false;
        }
    }

    public bool GetCurrency(string name, out CurrencyEntity entity)
    {
        entity = null;

        for (int i = 0, length = currencies.Count; i < length; i++)
        {
            if (currencies[i].Name == name)
            {
                entity = currencies[i];
                return true;
            }
        }

        return false;

        //entity = currencies.Find(e => e.Name == name);

        //return entity != null;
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
