using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridTile
{
    public int X { get; }
    public int Y { get; }

    private Rect rect;

    public bool State = false;

    public GridTile(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void SetRect(Rect rect)
    {
        this.rect = rect;
    }

    public bool IsMouseInside(Vector2 position)
    {
        return rect.Contains(position);
    }
}
