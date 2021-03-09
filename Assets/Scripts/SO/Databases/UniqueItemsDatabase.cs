using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UniqueItemsDatabase<T> : GenericDatabase<T> where T : UniqueItem
{
    public bool GetItem(string id, ref T uniqueItem)
    {
        for (int i = 0; i < Items.Length; i++)
        {
            T item = Items[i] as T;

            if (item.Id == id)
            {
                uniqueItem = item;
                return true;
            }
        }

        Debug.LogError($"ITEM WITH ID [{id}] DOESNT EXISTS!");

        return false;
    }
}
