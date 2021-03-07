using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Wallet : MonoBehaviour
{
    [SerializeField] protected Currency currency = new Currency();
}
