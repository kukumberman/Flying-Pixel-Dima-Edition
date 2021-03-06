using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundLayer : MonoBehaviour
{
    public float HorizontalSpeed = 0;
    public Vector2 Speed = Vector2.zero;

    private SpriteRenderer spriteRenderer = null;

    private int childCount = 0;

    public float Width { get; private set; } = 0;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Width = spriteRenderer.bounds.size.x;

        childCount = transform.childCount;
    }

    public void DestroyChildrens()
    {
        Destroy(spriteRenderer);

        for (int i = childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            Destroy(child.gameObject);
        }
    }
}