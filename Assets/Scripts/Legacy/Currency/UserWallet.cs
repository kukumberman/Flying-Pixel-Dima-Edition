using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserWallet : Wallet
{
    private SaveBehaviour saveBehaviour = null;

    protected override void Initialize()
    {
        saveBehaviour = GetComponent<SaveBehaviour>();

        if (saveBehaviour.Load(ref currency))
        {
            Debug.Log("wallet save loaded");
        }
        else
        {
            PopulateCurrency(true);
        }

        ForceEvent();
    }

    public override bool Add(CurrencyEntity currencyEntity)
    {
        bool success = base.Add(currencyEntity);

        if (success)
        {
            saveBehaviour.Save(currency);
        }

        return success;
    }

    public override bool Subtract(CurrencyEntity currencyEntity)
    {
        bool success = base.Subtract(currencyEntity);

        if (success)
        {
            saveBehaviour.Save(currency);
        }

        return success;
    }
}
