using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Skin Database]", menuName = "SO/DB/Skin Database")]
public class SkinDatabase : GenericDatabase<SkinPartDatabase>
{
    public int GetMaxCount()
    {
        int count = 0;

        for (int i = 0; i < Items.Length; i++)
        {
            var db = Items[i];

            int length = db.Items.Length;

            if (length > count)
            {
                count = length;
            }
        }

        return count;
    }
}
