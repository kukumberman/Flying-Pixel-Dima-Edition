using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InfoWindow : BaseWindow
{
    [SerializeField] private TextAsset[] textAssets = null;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI titleLabel = null;
    [SerializeField] private TextMeshProUGUI contentLabel = null;

    [Header("Animation")]
    [SerializeField] private AnimatedElementUI[] animatedElements = null;

    private void Start()
    {
        ChangeState(false, true);
    }

    public void ChangeTextContent(int index)
    {
        string text = textAssets[index].text;

        contentLabel.text = text;
    }

    public override void ChangeState(bool active, bool isImmediately)
    {
        for (int i = 0; i < animatedElements.Length; i++)
        {
            animatedElements[i].ChangeState(active, isImmediately);
        }
    }
}
