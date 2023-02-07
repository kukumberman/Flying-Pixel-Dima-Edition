using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChampionshipLabel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label = null;

    private Championship championship = null;

    private int value = 0;

    private void Awake()
    {
        championship = FindObjectOfType<Championship>();
    }

    private void Start()
    {
        UpdateLabel();
    }

    private void OnEnable()
    {
        championship.OnAmountChanged += OnAmountChanged;
    }

    private void OnDisable()
    {
        championship.OnAmountChanged -= OnAmountChanged;
    }

    private void OnAmountChanged(int amount)
    {
        value = amount;

        UpdateLabel();
    }

    private void UpdateLabel()
    {
        label.text = value.ToString();
    }
}
