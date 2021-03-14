using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PaidItemButton : MonoBehaviour
{
    [SerializeField] private Image mainImage = null;

    [Header("Paid Content")]
    [SerializeField] private Image currencyImage = null;
    [SerializeField] private TextMeshProUGUI priceLabel = null;

    [Header("Free Content")]
    [SerializeField] private TextMeshProUGUI selectLabel = null;

    [Header("Colors")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color boughtColor = Color.green;
    [SerializeField] private Color lockedColor = Color.red;

    private CurrencyDatabase currencyDatabase = null;

    private void Awake()
    {
        Storage storage = FindObjectOfType<Storage>();

        currencyDatabase = storage.CurrencyDatabase;
    }

    public void UpdateVisual(bool isUnlocked, bool isSelected, CurrencyEntity price)
    {
        currencyImage.gameObject.SetActive(!isUnlocked);
        priceLabel.gameObject.SetActive(!isUnlocked);

        selectLabel.gameObject.SetActive(isUnlocked);

        if (isUnlocked)
        {
            mainImage.color = isSelected ? selectedColor : boughtColor;

            selectLabel.text = isSelected ? "Выбрано" : "Выбрать";
        }
        else
        {
            currencyImage.sprite = currencyDatabase.GetSprite(price.Name);
            priceLabel.text = price.Amount.ToString();
            mainImage.color = lockedColor;
        }
    }
}
