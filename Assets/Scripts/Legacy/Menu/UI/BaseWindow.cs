using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseWindow : MonoBehaviour
{
    [SerializeField] protected GameObject content = null;

    public abstract void ChangeState(bool active, bool isImmediately);
}
