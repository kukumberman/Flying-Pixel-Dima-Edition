using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class GridWindow : EditorWindow
{
    private int sideWindowWidth = 300;
    private int cellSize = 50;

    private Vector2Int gridSize = Vector2Int.one * 5;
    private int spacing = 10;

    private GridTile[,] area = null;

    private Vector2Int clickedTile = Vector2Int.zero;
    private string gridText = "";

    private ObstacleTileBrush tileBrush = null;

    [MenuItem("Mondi/Grid Window %#g")]
    private static void OpenWindow()
    {
        GetWindow<GridWindow>();
    }

    private void OnEnable()
    {
        InitGrid();

        tileBrush = Resources.Load<ObstacleTileBrush>("[Obstacle Tile Brush]");
    }

    private void OnGUI()
    {
        Event e = Event.current;

        DrawSide();
        DrawGrid();

        HandleEvent(e);
    }

    private void InitGrid()
    {
        area = new GridTile[gridSize.x, gridSize.y];

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                GridTile tile = new GridTile(x, y);
                area[x, y] = tile;
            }
        }
    }

    private void DrawSide()
    {
        Rect rect = new Rect(position.width - sideWindowWidth, 0, sideWindowWidth, position.height);
        GUILayout.BeginArea(rect, EditorStyles.helpBox);

        EditorGUI.BeginChangeCheck();

        gridSize = EditorGUILayout.Vector2IntField("Grid Size", gridSize);

        if (EditorGUI.EndChangeCheck())
        {
            if (gridSize.x < 1) gridSize.x = 1;
            if (gridSize.y < 1) gridSize.y = 1;

            InitGrid();
        }

        spacing = EditorGUILayout.IntField("Spacing", spacing);

        tileBrush = EditorGUILayout.ObjectField("Tile Brush", tileBrush, typeof(ObstacleTileBrush), false) as ObstacleTileBrush;

        //
        EditorGUILayout.Vector2IntField("Clicked Tile", clickedTile);

        bool[] shape = GetNeighbors(clickedTile.x, clickedTile.y).Shape;

        gridText = "";
        for (int i = 0; i < shape.Length; i++)
        {
            int value = shape[i] ? 1 : 0;
            gridText += value.ToString();
            if (i > 0 && (i + 1) % 3 == 0) gridText += "\n";
        }

        GUI.enabled = false;
        EditorGUILayout.TextArea(gridText);
        GUI.enabled = true;
        //

        if (GUILayout.Button("Create Obstacle"))
        {
            OnClickCreateObstacle();
        }

        GUILayout.EndArea();
    }

    private void DrawGrid()
    {
        Vector2 center = position.center - position.position;

        for (int y = 0, height = gridSize.y; y < height; y++)
        {
            for (int x = 0, width = gridSize.x; x < width; x++)
            {
                Vector2 position = GetCellPosition(x, y) + center;
                position.x -= sideWindowWidth * 0.5f;

                DrawCell(x, y, position);
            }
        }
    }

    private void HandleEvent(Event e)
    {
        Vector2 mousePos = e.mousePosition;

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                var tile = area[x, y];

                if (tile.IsMouseInside(mousePos))
                {
                    if (e.type == EventType.MouseDown)
                    {
                        if (e.button == 0)
                        {
                            tile.State = !tile.State;
                        }
                        else if (e.button == 1)
                        {
                            clickedTile = new Vector2Int(tile.X, tile.Y);
                        }

                        Repaint();
                    }
                }
            }
        }
    }

    private void DrawCell(int x, int y, Vector2 position)
    {
        Vector2 rectSize = Vector2Int.one * cellSize;

        Rect cellRect = new Rect(position - rectSize * 0.5f, rectSize);

        area[x, y].SetRect(cellRect);

        int index = y * gridSize.x + x;
        string label = $"{index} = {x}:{y}";

        bool value = area[x, y].State;

        GUI.color = value ? Color.red : Color.white;

        GUIContent content = new GUIContent(label);

        //if (value)
        //{
        //    var tile = tileBrush.GetTile(GetNeighbors(x, y));
        //    if (tile) content = new GUIContent(tile.GetSprite().texture);
        //}

        GUI.Box(cellRect, content, EditorStyles.helpBox);
    }

    private Vector2 GetCellPosition(int x, int y)
    {
        Vector2 temp = new Vector2(0.5f, -0.5f);

        Vector2 xy = new Vector2(x, -y);
        Vector2 gridPos = new Vector2(-gridSize.x * 0.5f, gridSize.y * 0.5f);
        Vector2 pos = gridPos + xy + temp;
        Vector2 position = pos * cellSize + pos * spacing;

        return position;
    }

    private void IterateGrid()
    {
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                bool isTile = area[x, y].State;

                if (isTile)
                {
                    bool[] shape = GetNeighbors(x, y).Shape;

                    int index = y * gridSize.x + x;

                    string text = $"{index}: {string.Join(" ", shape)} = {shape.Length}";
                    //Debug.Log(text);
                }
            }
        }
    }

    private GridShape GetNeighbors(int gridX, int gridY)
    {
        //bool[] shape = new bool[9];

        List<bool> shape = new List<bool>();

        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                if (x == 0 && y == 0)
                {
                    shape.Add(true);
                    continue;
                }

                int _x = gridX + x;
                int _y = gridY - y; // inverted
                bool inside = IsInside(_x, _y);
                
                if (inside)
                {
                    bool value = area[_x, _y].State;
                    shape.Add(value);
                }
                else
                {
                    shape.Add(false);
                }
            }
        }

        return new GridShape(shape.ToArray());
    }

    private bool IsInside(int x, int y)
    {
        return x >= 0 && x < gridSize.x && y >= 0 && y < gridSize.y;
    }

    private void OnClickCreateObstacle()
    {
        Sprite sprite = tileBrush.GetSprite();

        Vector2 spriteSize = sprite.bounds.extents * 2;

        var obstacle = new GameObject("[Obstacle]").transform;

        for (int y = 0; y < gridSize.y; y++)
        {
            for (int x = 0; x < gridSize.x; x++)
            {
                if (area[x, y].State == false) continue;

                Vector2 xy = new Vector2(x, y);

                var spriteRenderer = new GameObject($"{x}:{y}").AddComponent<SpriteRenderer>();
                spriteRenderer.transform.position = xy * spriteSize;
                spriteRenderer.sprite = sprite;

                spriteRenderer.transform.SetParent(obstacle);
            }
        }
    }
}
