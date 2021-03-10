using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterVisual : MonoBehaviour
{
    private SkinManager skinManager = null;

    private void Awake()
    {
        skinManager = FindObjectOfType<SkinManager>();
    }

    private void OnEnable()
    {
        skinManager.OnSkinChanged += OnSkinChanged;
    }

    private void OnDisable()
    {
        skinManager.OnSkinChanged -= OnSkinChanged;
    }

    protected abstract void OnSkinChanged(SkinManager.OnSkinChangedEventArgs args);
}
