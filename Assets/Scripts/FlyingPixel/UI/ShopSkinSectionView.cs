using System;
using Core;
using FlyingPixel.Config;
using FlyingPixel.Enums;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace FlyingPixel.UI
{
    public sealed class ShopSkinSectionModel : Observable
    {
        public int Index;
        public SkinSectionType SectionType;

        public string Title;
        public int MaxCount;
        
        public int SkinIndex;
        public Sprite Sprite;
        public ConfigSkin CfgSkin;
        public bool IsSelected;
        public bool IsPurchased;
        public bool HasEnoughMoney;
    }

    public sealed class ShopSkinSectionView : BehaviourWithModel<ShopSkinSectionModel>
    {
        public event Action<ShopSkinSectionView> OnNextButtonClicked;
        public event Action<ShopSkinSectionView> OnPreviousButtonClicked;
        public event Action<ShopSkinSectionView> OnInteractButtonClicked;

        [SerializeField] private Text _txtTitle;
        [SerializeField] private Text _txtCounter;
        [SerializeField] private Image _imgSkin;
        [SerializeField] private Image _imgSkinOutline;

        [Space]
        [SerializeField] private Button _btnNext;
        [SerializeField] private Button _btnPrev;
        [SerializeField] private Button _btnInteract;

        [Space]
        [SerializeField] private GameObject _containerPrice;
        [SerializeField] private GameObject _containerDefault;
        [SerializeField] private Text _txtPrice;
        [SerializeField] private Text _txtState;

        public int Index => Model.Index;
        public SkinSectionType SectionType => Model.SectionType;
        public string Id => Model.CfgSkin.Id;

        protected override void OnEnable()
        {
            _btnNext.onClick.AddListener(ButtonNextClickHandler);
            _btnPrev.onClick.AddListener(ButtonPreviousClickHandler);
            _btnInteract.onClick.AddListener(ButtonInteractClickHandler);
        }

        protected override void OnDisable()
        {
            _btnNext.onClick.RemoveListener(ButtonNextClickHandler);
            _btnPrev.onClick.RemoveListener(ButtonPreviousClickHandler);
            _btnInteract.onClick.RemoveListener(ButtonInteractClickHandler);
        }

        protected override void OnModelChanged(ShopSkinSectionModel model)
        {
            _txtTitle.text = model.Title;
            _txtCounter.text = $"{model.SkinIndex + 1} / {model.MaxCount}";
            _imgSkin.sprite = model.Sprite;
            _imgSkinOutline.sprite = model.Sprite;

            _containerPrice.SetActive(!model.IsPurchased);
            _containerDefault.SetActive(model.IsPurchased);

            _txtPrice.text = $"{model.CfgSkin.Price}";
            _txtPrice.color = model.HasEnoughMoney ? Color.black : Color.red;

            _txtState.text = model.IsSelected ? "Equipped" : "Select";
        }

        private void ButtonNextClickHandler()
        {
            OnNextButtonClicked.SafeInvoke(this);
        }

        private void ButtonPreviousClickHandler()
        {
            OnPreviousButtonClicked.SafeInvoke(this);
        }

        private void ButtonInteractClickHandler()
        {
            OnInteractButtonClicked.SafeInvoke(this);
        }
    }
}
