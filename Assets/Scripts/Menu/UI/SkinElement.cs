using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinElement : MonoBehaviour
{
    [SerializeField] private Image skinImage = null;
    [SerializeField] private Button button = null;

    public void UpdateVisual(Sprite sprite)
    {
        skinImage.sprite = sprite;
    }

    public void SetClickAction(UnityEngine.Events.UnityAction action)
    {
        button.onClick.AddListener(action);
    }
}
