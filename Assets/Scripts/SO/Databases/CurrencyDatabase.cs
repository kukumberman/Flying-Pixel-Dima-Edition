using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Currency Database]", menuName = "SO/DB/Currency Database")]
public class CurrencyDatabase : GenericDatabase<CurrencyItem>
{
    public string[] GetNames()
    {
        string[] names = new string[Items.Length];

        for (int i = 0; i < names.Length; i++)
        {
            CurrencyItem item = Items[i];
            names[i] = item.Name;
        }

        return names;
    }
}
