using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Extensions
{
    public static void DestroyChildrens(this Transform transform)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            Object.Destroy(child.gameObject);
        }
    }
}
