using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#pragma warning disable CS0414

public class AttrDemo : MonoBehaviour
{
    //[SerializeField, ShowSprite] private Sprite sprite = null;
    //[SerializeField, ShowSprite] private string text = "Hello, World!";
    //[SerializeField, ShowSprite] private Texture2D texture = null;

    private void Start()
    {
        OnStart();
    }

    private void OnStart()
    {
        Foo();
    }

    private void Foo()
    {
        DebugManager.Log("on start");
    }

    public void Bar()
    {
        DebugManager.Log("bar");
    }
}
