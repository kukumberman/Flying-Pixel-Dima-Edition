using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UniqueItemsDatabase : GenericDatabase<UniqueItem>
{
    public bool GetItem(string id, ref UniqueItem uniqueItem)
    {
        for (int i = 0; i < Items.Length; i++)
        {
            UniqueItem item = Items[i];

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
