using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkinShopWindow : BaseWindow
{
    [Header("Shop Window")]
    [SerializeField] private PaidItemButton paidItemButton = null;
    
    public override void ChangeState(bool active)
    {
        content.SetActive(active);

        //to do: replace with animations
    }
}
