using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickableCurrencyItem : PickableItem
{
    [SerializeField] private CurrencyEntity currency = null;

    private GameplayWallet wallet = null;

    private void Awake()
    {
        wallet = FindObjectOfType<GameplayWallet>();
    }

    public override void Pickup()
    {
        if (wallet.Add(currency))
        {
            // to do:
            // play sound

            Destroy(gameObject);
        }
    }
}
