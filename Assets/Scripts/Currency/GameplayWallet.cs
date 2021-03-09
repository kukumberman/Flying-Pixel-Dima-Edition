using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayWallet : Wallet
{
    protected override void Initialize()
    {
        PopulateCurrency(false);

        ForceEvent();
    }
}
