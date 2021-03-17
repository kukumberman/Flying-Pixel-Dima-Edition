using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GridShape
{
    [SerializeField] private bool[] shape = new bool[9];

    public bool[] Shape => shape;

    public GridShape()
    {

    }

    public GridShape(bool[] area)
    {
        shape = area;
    }
}
