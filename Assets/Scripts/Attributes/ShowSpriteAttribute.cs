using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowSpriteAttribute : PropertyAttribute
{
    public int Size { get; }

    public ShowSpriteAttribute(int size = 64)
    {
        Size = Mathf.Clamp(size, 32, 128);
    }
}
