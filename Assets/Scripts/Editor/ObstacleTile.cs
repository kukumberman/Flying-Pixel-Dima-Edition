using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Obstacle Tile]", menuName = "SO/Editor/Obstacle Tile")]
public class ObstacleTile : ScriptableObject
{
    [SerializeField] private List<Sprite> sprites = new List<Sprite>();

    //[SerializeField] private bool[] area = new bool[9];
    [SerializeField] private GridShape area = new GridShape();

    public Sprite GetSprite()
    {
        return sprites[0];
    }

    public bool IsEqual(GridShape shape)
    {
        for (int i = 0; i < area.Shape.Length; i++)
        {
            if (area.Shape[i] != shape.Shape[i])
            {
                return false;
            }
        }

        return true;
    }
}
