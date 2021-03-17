using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Obstacle Tile Brush]", menuName = "SO/Editor/Obstacle Tile Brush")]
public class ObstacleTileBrush : ScriptableObject
{
    [SerializeField] private int spriteIndex = 0;

    [SerializeField] private ObstacleTile[] tiles = null;

    public Sprite GetSprite()
    {
        return tiles[spriteIndex].GetSprite();
    }

    public ObstacleTile GetTile(GridShape shape)
    {
        for (int i = 0; i < tiles.Length; i++)
        {
            ObstacleTile tile = tiles[i];

            if (tile.IsEqual(shape))
            {
                return tile;
            }
        }

        return null;
    }
}
