using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayWallet : Wallet
{
    protected override void Awake()
    {
        base.Awake();

        PopulateCurrency(false);
    }

    public override bool GetCurrency(string name, out CurrencyEntity entity)
    {
        if (!isInitialized) PopulateCurrency(false);

        return base.GetCurrency(name, out entity);
    }
}
