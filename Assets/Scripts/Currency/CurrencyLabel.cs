using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrencyLabel : MonoBehaviour
{
    [SerializeField] private Wallet wallet = null;
    [SerializeField, Currency] private string currencyName = "";

    [Header("UI")]
    [SerializeField] private Text amountLabel = null;
    [SerializeField] private Image currencyImage = null;

    private CurrencyEntity currencyEntity = null;

    private Storage storage = null;

    private void Awake()
    {
        storage = FindObjectOfType<Storage>();

        currencyImage.sprite = storage.CurrencyDatabase.GetSprite(currencyName);

        wallet.GetCurrency(currencyName, out currencyEntity);
    }

    private void Start()
    {
        OnCurrencyAmountChanged(currencyEntity.Amount);
    }

    private void OnEnable()
    {
        currencyEntity.OnAmountChanged += OnCurrencyAmountChanged;
    }

    private void OnDisable()
    {
        currencyEntity.OnAmountChanged -= OnCurrencyAmountChanged;
    }

    private void OnCurrencyAmountChanged(int amount)
    {
        string text = amount.ToString();

        amountLabel.text = text;
    }
}
