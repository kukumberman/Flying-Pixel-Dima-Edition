using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Wallet : MonoBehaviour
{
    [SerializeField] protected Currency currency = new Currency();

    public bool GetCurrency(string name, out CurrencyEntity entity)
    {
        return currency.GetCurrency(name, out entity);
    }

    public virtual bool Add(CurrencyEntity currencyEntity)
    {
        if (currency.GetCurrency(currencyEntity.Name, out CurrencyEntity entity))
        {
            entity.Amount += currencyEntity.Amount;

            return true;
        }

        return false;
    }

    public virtual bool Subtract(CurrencyEntity currencyEntity)
    {
        if (currency.GetCurrency(currencyEntity.Name, out CurrencyEntity entity))
        {
            entity.Amount -= currencyEntity.Amount;

            return true;
        }

        return false;
    }
}
