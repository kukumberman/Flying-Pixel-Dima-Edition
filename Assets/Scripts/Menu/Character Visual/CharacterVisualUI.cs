using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterVisualUI : CharacterVisual
{
    [Header("Body, Eyes, Mouth")]
    [SerializeField] private Image[] images = null;

    protected override void OnSkinChanged(SkinManager.OnSkinChangedEventArgs args)
    {
        for (int i = 0; i < images.Length; i++)
        {
            SkinItem item = args.SkinItems[i];

            images[i].sprite = item.Sprite;
        }
    }
}
