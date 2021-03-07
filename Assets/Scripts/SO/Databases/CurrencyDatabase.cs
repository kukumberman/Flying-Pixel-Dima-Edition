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

    public Sprite GetSprite(string name)
    {
        for (int i = 0; i < Items.Length; i++)
        {
            CurrencyItem item = Items[i];

            if (item.Name == name)
            {
                return item.Sprite;
            }
        }

        return null;
    }
}
