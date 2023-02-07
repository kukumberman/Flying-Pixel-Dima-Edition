using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CurrencyLabel : MonoBehaviour
{
    [SerializeField] private Wallet wallet = null;
    [SerializeField, Currency] private string currencyName = "";

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI amountLabel = null;
    [SerializeField] private Image currencyImage = null;

    private CurrencyEntity currencyEntity = null;

    private Storage storage = null;

    private void Awake()
    {
        storage = FindObjectOfType<Storage>();

        currencyImage.sprite = storage.CurrencyDatabase.GetSprite(currencyName);
    }

    private void OnEnable()
    {
        wallet.OnWalletInitialized += OnWalletInitialized;
    }

    private void OnDisable()
    {
        wallet.OnWalletInitialized -= OnWalletInitialized;
    }

    private void OnDestroy()
    {
        currencyEntity.OnAmountChanged -= OnCurrencyAmountChanged;
    }

    private void OnWalletInitialized()
    {
        if (wallet.GetCurrency(currencyName, out currencyEntity))
        {
            currencyEntity.OnAmountChanged += OnCurrencyAmountChanged;

            OnCurrencyAmountChanged(currencyEntity.Amount);

            Debug.Log($"label [{currencyEntity.Name} initialized!]");
        }
        else
        {
            Debug.Log("shit happens");
        }
    }

    private void OnCurrencyAmountChanged(int amount)
    {
        string text = amount.ToString();

        amountLabel.text = text;
    }
}
