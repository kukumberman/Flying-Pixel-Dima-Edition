using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterVisualSprite : CharacterVisual
{
    [SerializeField] private SpriteRenderer shadow = null;

    [Header("Body, Eyes, Mouth")]
    [SerializeField] private SpriteRenderer[] spriteRenderers = null;

    protected override void OnSkinChanged(SkinManager.OnSkinChangedEventArgs args)
    {
        shadow.sprite = args.SkinItems[0].Sprite;

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            SkinItem item = args.SkinItems[i];

            spriteRenderers[i].sprite = item.Sprite;
        }
    }
}
