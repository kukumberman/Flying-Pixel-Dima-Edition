using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinShopWindow : BaseWindow
{
    [Header("Shop Window")]
    [SerializeField] private PaidItemButton paidItemButton = null;
    [SerializeField] private Image previewImage = null;

    [Header("Wallet")]
    [SerializeField] private UserWallet wallet = null;

    //[Header("Tabs")]
    //[SerializeField] private GameObject[] tabs = null;
    [Header("Animation")]
    [SerializeField] private AnimatedElementUI[] animatedElements = null;

    [Header("Grid")]
    [SerializeField] private SkinElement skinElementPrefab = null;
    [SerializeField] private Transform skinElementsParent = null;

    private SkinElement[] skinElements = null;

    private SkinDatabase skinDatabase = null;

    private SkinManager skinManager = null;

    private int tabIndex = 0;
    private int skinIndex = 0;

    private void Start()
    {
        skinManager = FindObjectOfType<SkinManager>();

        Storage storage = FindObjectOfType<Storage>();
        skinDatabase = storage.SkinDatabase;

        PopulateElements();

        OnTabClicked(tabIndex);

        ChangeState(false, true);
    }

    private void PopulateElements()
    {
        skinElementsParent.DestroyChildrens();

        int maxCount = skinDatabase.GetMaxCount();

        skinElements = new SkinElement[maxCount];

        for (int i = 0; i < maxCount; i++)
        {
            SkinElement e = Instantiate(skinElementPrefab, skinElementsParent);

            int skinIndex = i;
            e.SetClickAction(() => OnSkinClicked(skinIndex));

            skinElements[i] = e;
        }
    }

    public override void ChangeState(bool active, bool isImmediately)
    {
        if (active)
        {
            skinIndex = tabIndex = 0;

            UpdateVisual();
        }

        for (int i = 0; i < animatedElements.Length; i++)
        {
            animatedElements[i].ChangeState(active, isImmediately);
        }
    }

    public void OnTabClicked(int index)
    {
        tabIndex = index;

        skinIndex = 0;

        int skinsCount = skinDatabase.Items[tabIndex].Items.Length;

        for (int i = 0; i < skinElements.Length; i++)
        {
            bool active = i < skinsCount;

            if (active)
            {
                SkinItem item = skinDatabase.Items[tabIndex].Items[i];
                skinElements[i].UpdateVisual(item.Sprite);
            }

            skinElements[i].gameObject.SetActive(active);
        }

        UpdateVisual();
    }

    public void OnArrowClicked(bool forward)
    {
        int amount = forward ? 1 : -1;

        skinIndex += amount;

        int skinsCount = skinDatabase.Items[tabIndex].Items.Length;

        if (skinIndex == skinsCount)
        {
            skinIndex = 0;
        }
        else if (skinIndex == -1)
        {
            skinIndex = skinsCount - 1;
        }

        UpdateVisual();
    }

    public void OnPaidButtonClicked()
    {
        SkinItem item = GetSkinItem();

        bool isUnlocked = skinManager.IsItemUnlocked(item.Id, tabIndex);
        bool isSelected = skinManager.IsItemSelected(item.Id, tabIndex);

        if (!isSelected)
        {
            if (isUnlocked)
            {
                skinManager.SelectSkinPart(item.Id, tabIndex);
            }
            else
            {
                if (wallet.HasEnoughMoney(item.Price))
                {
                    wallet.Subtract(item.Price);

                    skinManager.AddSkinPart(item.Id, tabIndex);
                }
                else
                {
                    Debug.Log($"not enough money for {item.Id}");
                }
            }
        }

        UpdateVisual();
    }

    private void OnSkinClicked(int index)
    {
        skinIndex = index;

        UpdateVisual();
    }

    private SkinItem GetSkinItem()
    {
        SkinItem skinItem = skinDatabase.Items[tabIndex].Items[skinIndex];

        return skinItem;
    }

    private void UpdateVisual()
    {
        SkinItem skinItem = GetSkinItem();

        previewImage.sprite = skinItem.Sprite;

        bool isUnlocked = skinManager.IsItemUnlocked(skinItem.Id, tabIndex);
        bool isSelected = skinManager.IsItemSelected(skinItem.Id, tabIndex);

        //Debug.Log($"{skinItem.Id}, U: {isUnlocked}, S: {isSelected}");

        paidItemButton.UpdateVisual(isUnlocked, isSelected, skinItem.Price);
    }
}
