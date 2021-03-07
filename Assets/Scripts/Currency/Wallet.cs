using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Wallet : MonoBehaviour
{
    [SerializeField] protected Currency currency = new Currency();

    private Storage storage = null;

    protected bool isInitialized = false;

    protected virtual void Awake()
    {
        storage = FindObjectOfType<Storage>();
    }

    protected void PopulateCurrency(bool startAmount)
    {
        if (isInitialized)
        {
            Debug.LogWarning("Trying to populate already full wallet!");
            return;
        }

        // костыли с инициализацией
        // дело в том что этот медод вызывается в Awake
        // и в то же время CurrencyLabel кеширует свой CurrencyEntity (в Awake)
        // лучше стоит указать Execution Order

        storage = FindObjectOfType<Storage>();

        currency.Clear();

        for (int i = 0, length = storage.CurrencyDatabase.Items.Length; i < length; i++)
        {
            CurrencyItem item = storage.CurrencyDatabase.Items[i];

            string currencyName = item.Name;
            int amount = startAmount ? item.StartAmount : 0;

            var c = new CurrencyEntity(currencyName, amount);
            currency.Add(c);
        }

        isInitialized = true;
    }

    public virtual bool GetCurrency(string name, out CurrencyEntity entity)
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
