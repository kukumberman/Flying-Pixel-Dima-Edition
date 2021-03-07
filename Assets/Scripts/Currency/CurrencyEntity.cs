using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

//https://github.com/familiarstr4ng3r/binbar-wagon-scripts/blob/master/Assets/_Test%20Currency/CurrencyEntity.cs
//https://github.com/Earth-Power-Games/2d-runner/blob/main/Assets/Scripts/Menu/Currency/CurrencyEntity.cs
[Serializable]
public class CurrencyEntity
{
    public event Action<int> OnAmountChanged;

    [SerializeField] private string name = string.Empty;
    [SerializeField] private int amount = 0;

    public string Name => name;

    public int Amount
    {
        get => amount;
        set
        {
            amount = value;

            OnAmountChanged?.Invoke(amount);
        }
    }

    public CurrencyEntity(string _name, int _amount)
    {
        name = _name;
        amount = _amount;
    }
}
