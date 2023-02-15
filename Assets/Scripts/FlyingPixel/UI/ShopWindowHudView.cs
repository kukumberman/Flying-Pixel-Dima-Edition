using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using FlyingPixel.Enums;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace FlyingPixel.UI
{
    public sealed class ShopWindowModel : Observable
    {
        public int Coins;
        public int Diamonds;

        public Sprite BodySprite;
        public Sprite EyesSprite;
        public Sprite MouthSprite;

        public bool SkinResetAvailable;

        public ShopSkinSectionModel[] SectionModels;
    }

    public sealed class ShopWindowHudView : BaseHudWithModel<ShopWindowModel>
    {
        public event Action OnCloseButtonClicked;
        public event Action OnResetButtonClicked;

        [SerializeField] private Button _btnClose;
        [SerializeField] private Button _btnReset;

        [Space]
        [SerializeField] private Text _txtCoins;
        [SerializeField] private Text _txtDiamonds;

        [Space]
        [SerializeField] private ShopSkinSectionView[] _sections;

        [Space]
        [SerializeField] private PlayerSkinImageView _skinView;

        public ShopSkinSectionView[] Sections => _sections;

        protected override void OnEnable()
        {
            _btnClose.onClick.AddListener(ButtonCloseClickHandler);
            _btnReset.onClick.AddListener(ButtonResetClickHandler);
        }

        protected override void OnDisable()
        {
            _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
            _btnReset.onClick.RemoveListener(ButtonResetClickHandler);
        }

        protected override void OnApplyModel(ShopWindowModel model)
        {
            for (int i = 0; i < _sections.Length; i++)
            {
                _sections[i].Model = model.SectionModels[i];
            }
        }

        protected override void OnModelChanged(ShopWindowModel model)
        {
            _txtCoins.text = $"{model.Coins}";
            _txtDiamonds.text = $"{model.Diamonds}";

            _skinView.UpdateSkin(model.BodySprite, model.EyesSprite, model.MouthSprite);

            _btnReset.gameObject.SetActive(model.SkinResetAvailable);
        }

        private void ButtonCloseClickHandler()
        {
            OnCloseButtonClicked.SafeInvoke();
        }

        private void ButtonResetClickHandler()
        {
            OnResetButtonClicked.SafeInvoke();
        }
    }

    public sealed class ShopWindowHudMediator : Mediator<ShopWindowHudView>
    {
        [Inject] private HudManager _hudManager;
        [Inject] private FlyingPixelGameModel _gameModel;
        [Inject] private Managers.SkinManager _skinManager;

        private ShopSkinSectionModel[] _sectionModels;

        private ShopWindowModel _shopModel;

        protected override void Show()
        {
            _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
            _view.OnResetButtonClicked += View_OnResetButtonClicked;

            SubscribeToSections();

            CreateDefaultSectionModels();

            _shopModel = new ShopWindowModel
            {
                Coins = _gameModel.Coins,
                Diamonds = _gameModel.Diamonds,
                BodySprite = _skinManager.GetSelectedSprite(SkinSectionType.Body),
                EyesSprite = _skinManager.GetSelectedSprite(SkinSectionType.Eyes),
                MouthSprite = _skinManager.GetSelectedSprite(SkinSectionType.Mouth),
                SectionModels = _sectionModels,
            };

            _view.Model = _shopModel;
        }

        protected override void Hide()
        {
            _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;

            UnsubscribeFromSections();
        }

        private void CreateDefaultSectionModels()
        {
            _sectionModels = new ShopSkinSectionModel[]
            {
                new ShopSkinSectionModel() { Title = "Eyes", SectionType = SkinSectionType.Eyes },
                new ShopSkinSectionModel() { Title = "Mouth", SectionType = SkinSectionType.Mouth },
                new ShopSkinSectionModel() { Title = "Body", SectionType = SkinSectionType.Body },
            };

            for (int i = 0; i < _sectionModels.Length; i++)
            {
                var model = _sectionModels[i];
                model.Index = i;

                var type = model.SectionType;

                var selectedId = _skinManager.GetSelectedSkinId(type);
                var collection = _skinManager.GetCollectionOfSkins(type);

                var index = collection.FindIndex(skin => skin.Id == selectedId);

                model.CfgSkin = collection[index];
                model.SkinIndex = index;
                model.MaxCount = collection.Count;
                model.Sprite = _skinManager.GetSpriteById(type, selectedId);
                model.IsSelected = true;
                model.IsPurchased = true;
                model.HasEnoughMoney = true;
            }
        }

        private void SubscribeToSections()
        {
            foreach (var section in _view.Sections)
            {
                section.OnNextButtonClicked += Section_OnNextButtonClicked;
                section.OnPreviousButtonClicked += Section_OnPreviousButtonClicked;
                section.OnInteractButtonClicked += Section_OnInteractButtonClicked;
            }
        }

        private void UnsubscribeFromSections()
        {
            foreach (var section in _view.Sections)
            {
                section.OnNextButtonClicked -= Section_OnNextButtonClicked;
                section.OnPreviousButtonClicked -= Section_OnPreviousButtonClicked;
                section.OnInteractButtonClicked -= Section_OnInteractButtonClicked;
            }
        }

        private void View_OnCloseButtonClicked()
        {
            _hudManager.HideAdditional<ShopWindowHudMediator>();
        }

        private void View_OnResetButtonClicked()
        {
            _shopModel.BodySprite = _skinManager.GetSelectedSprite(SkinSectionType.Body);
            _shopModel.EyesSprite = _skinManager.GetSelectedSprite(SkinSectionType.Eyes);
            _shopModel.MouthSprite = _skinManager.GetSelectedSprite(SkinSectionType.Mouth);

            foreach (var sectionModel in _sectionModels)
            {
                var selectedSkinId = _skinManager.GetSelectedSkinId(sectionModel.SectionType);
                var collection = _skinManager.GetCollectionOfSkins(sectionModel.SectionType);
                var restoredIndex = collection.FindIndex(skin => skin.Id == selectedSkinId);

                sectionModel.SkinIndex = restoredIndex;

                UpdateSectionModel(sectionModel);

                sectionModel.SetChanged();
            }

            _shopModel.SkinResetAvailable = false;
            _shopModel.SetChanged();
        }

        private void Section_OnNextButtonClicked(ShopSkinSectionView section)
        {
            var model = _sectionModels[section.Index];
            UpdateSectionModelInDirection(model, + 1);
        }

        private void Section_OnPreviousButtonClicked(ShopSkinSectionView section)
        {
            var model = _sectionModels[section.Index];
            UpdateSectionModelInDirection(model, - 1);
        }

        private void Section_OnInteractButtonClicked(ShopSkinSectionView section)
        {
            var model = _sectionModels[section.Index];

            if (_skinManager.IsSkinPurchased(model.SectionType, model.CfgSkin.Id))
            {
                _skinManager.SetSelectedSkin(model.SectionType, model.CfgSkin.Id);

                _shopModel.SkinResetAvailable = IsSkinResetAvailable();
                _shopModel.SetChanged();

                foreach (var sectionModel in _sectionModels)
                {
                    UpdateSectionModel(sectionModel);
                    sectionModel.SetChanged();
                }

                return;
            }

            var purchasedSuccessfully = _skinManager.TryPurchaseSkin(model.SectionType, model.CfgSkin);

            if (purchasedSuccessfully)
            {
                _shopModel.Coins = _gameModel.Coins;
                _shopModel.SkinResetAvailable = IsSkinResetAvailable();
                _shopModel.SetChanged();

                foreach (var sectionModel in _sectionModels)
                {
                    UpdateSectionModel(sectionModel);
                    sectionModel.SetChanged();
                }
            }
        }

        private void UpdateSectionModelInDirection(ShopSkinSectionModel model, int direction)
        {
            var currentIndex = model.SkinIndex;
            var maxCount = model.MaxCount;

            if (currentIndex + direction >= maxCount)
            {
                currentIndex = 0;
            }
            else if (currentIndex + direction < 0)
            {
                currentIndex = maxCount - 1;
            }
            else
            {
                currentIndex += direction;
            }

            model.SkinIndex = currentIndex;
            
            UpdateSectionModel(model);

            model.SetChanged();

            switch (model.SectionType)
            {
                case SkinSectionType.Body:
                    _shopModel.BodySprite = model.Sprite;
                    break;
                case SkinSectionType.Eyes:
                    _shopModel.EyesSprite = model.Sprite;
                    break;
                case SkinSectionType.Mouth:
                    _shopModel.MouthSprite = model.Sprite;
                    break;
                default:
                    break;
            }

            _shopModel.SkinResetAvailable = IsSkinResetAvailable();

            _shopModel.SetChanged();
        }

        private void UpdateSectionModel(ShopSkinSectionModel model)
        {
            var type = model.SectionType;
            var collection = _skinManager.GetCollectionOfSkins(type);
            var selectedSkin = collection[model.SkinIndex];

            model.CfgSkin = selectedSkin;
            model.Sprite = _skinManager.GetSpriteById(type, selectedSkin.Id);

            model.IsSelected = _skinManager.GetSelectedSkinId(type) == selectedSkin.Id;
            model.IsPurchased = _skinManager.IsSkinPurchased(type, selectedSkin.Id);
            model.HasEnoughMoney = _gameModel.Coins >= selectedSkin.Price;
        }

        private bool IsSkinResetAvailable()
        {
            for (int i = 0; i < _sectionModels.Length; i++)
            {
                var sectionModel = _sectionModels[i];
                
                if (sectionModel.CfgSkin.Id != _skinManager.GetSelectedSkinId(sectionModel.SectionType))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
