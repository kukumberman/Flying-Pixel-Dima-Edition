using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Wallet : MonoBehaviour
{
    public event System.Action OnWalletInitialized;

    [SerializeField] protected Currency currency = new Currency();

    private Storage storage = null;

    protected virtual void Awake()
    {
        storage = FindObjectOfType<Storage>();
    }

    protected virtual void Start()
    {
        Initialize();
    }

    protected abstract void Initialize();

    protected void ForceEvent()
    {
        OnWalletInitialized?.Invoke();
    }

    protected void PopulateCurrency(bool startAmount)
    {
        currency.Clear();

        for (int i = 0, length = storage.CurrencyDatabase.Items.Length; i < length; i++)
        {
            CurrencyItem item = storage.CurrencyDatabase.Items[i];

            string currencyName = item.Name;
            int amount = startAmount ? item.StartAmount : 0;

            var c = new CurrencyEntity(currencyName, amount);
            currency.Add(c);
        }
    }

    public bool GetCurrency(string name, out CurrencyEntity entity)
    {
        return currency.GetCurrency(name, out entity);
    }

    public bool GetCurrency(int index, out CurrencyEntity entity)
    {
        return currency.GetCurrency(index, out entity);
    }

    public void Add(Wallet wallet)
    {
        for (int i = 0; i < currency.Count; i++)
        {
            if (wallet.GetCurrency(i, out var entity))
            {
                Add(entity);
            }
            else
            {
                Debug.LogWarning("add wallet shit happens");
            }
        }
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

    public bool HasEnoughMoney(CurrencyEntity currencyEntity)
    {
        if (currency.GetCurrency(currencyEntity.Name, out CurrencyEntity entity))
        {
            return entity.Amount >= currencyEntity.Amount;
        }

        return false;
    }
}
