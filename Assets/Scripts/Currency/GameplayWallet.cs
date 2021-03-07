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
}
