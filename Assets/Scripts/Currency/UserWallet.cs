using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserWallet : Wallet
{
    private SaveBehaviour saveBehaviour = null;

    private void Awake()
    {
        saveBehaviour = GetComponent<SaveBehaviour>();
    }

    public override bool Add(CurrencyEntity currencyEntity)
    {
        bool success = Add(currencyEntity);

        if (success)
        {
            saveBehaviour.Save(currency);
        }

        return success;
    }

    public override bool Subtract(CurrencyEntity currencyEntity)
    {
        bool success = Subtract(currencyEntity);

        if (success)
        {
            saveBehaviour.Save(currency);
        }

        return success;
    }
}
