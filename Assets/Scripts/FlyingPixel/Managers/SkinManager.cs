using Injection;
using FlyingPixel.Config;
using FlyingPixel.Enums;
using System.Collections.Generic;
using UnityEngine;

namespace FlyingPixel.Managers
{
    public sealed class SkinManager
    {
        [Inject] private FlyingPixelGameConfig _config;
        [Inject] private FlyingPixelGameModel _gameModel;
        [Inject] private FlyingPixelSpriteManager _spriteManager;

        public Sprite GetSelectedSprite(SkinSectionType type)
        {
            var typeNameLowercase = type.ToString().ToLower();
            var spriteName = ConvertId(GetSelectedSkinId(type));
            return _spriteManager.GetSprite($"skins/{typeNameLowercase}/{spriteName}");
        }

        public Sprite GetSpriteById(SkinSectionType type, string id)
        {
            var typeNameLowercase = type.ToString().ToLower();
            var spriteName = ConvertId(id);
            return _spriteManager.GetSprite($"skins/{typeNameLowercase}/{spriteName}");
        }

        public string GetSelectedSkinId(SkinSectionType type)
        {
            switch (type)
            {
                case SkinSectionType.Body:
                    return _gameModel.SelectedBody;
                case SkinSectionType.Eyes:
                    return _gameModel.SelectedEyes;
                case SkinSectionType.Mouth:
                    return _gameModel.SelectedMouth;
                default:
                    return "GetSelectedSkinId not implemented";
            }
        }

        public List<ConfigSkin> GetCollectionOfSkins(SkinSectionType type)
        {
            switch (type)
            {
                case SkinSectionType.Body:
                    return _config.BodySkins;
                case SkinSectionType.Eyes:
                    return _config.EyesSkins;
                case SkinSectionType.Mouth:
                    return _config.MouthSkins;
                default:
                    return null;
            }
        }

        public List<string> GetCollectionOfPurchasedIds(SkinSectionType type)
        {
            switch (type)
            {
                case SkinSectionType.Body:
                    return _gameModel.BodyIds;
                case SkinSectionType.Eyes:
                    return _gameModel.EyesIds;
                case SkinSectionType.Mouth:
                    return _gameModel.MouthIds;
                default:
                    return null;
            }
        }

        public void SetSelectedSkin(SkinSectionType type, string id)
        {
            switch (type)
            {
                case SkinSectionType.Body:
                    _gameModel.SelectedBody = id;
                    break;
                case SkinSectionType.Eyes:
                    _gameModel.SelectedEyes = id;
                    break;
                case SkinSectionType.Mouth:
                    _gameModel.SelectedMouth = id;
                    break;
                default:
                    break;
            }

            _gameModel.Save();
        }

        public bool IsSkinPurchased(SkinSectionType type, string id)
        {
            var collection = GetCollectionOfPurchasedIds(type);
            return collection.Contains(id);
        }

        public bool TryPurchaseSkin(SkinSectionType type, ConfigSkin skin)
        {
            if (GetSelectedSkinId(type) == skin.Id)
            {
                return false;
            }

            if (IsSkinPurchased(type, skin.Id))
            {
                return false;
            }

            if (_gameModel.Coins < skin.Price)
            {
                return false;
            }

            _gameModel.Coins -= skin.Price;
           
            SetSelectedSkin(type, skin.Id);

            var refToCollection = GetCollectionOfPurchasedIds(type);
            refToCollection.Add(skin.Id);

            _gameModel.Save();

            return true;
        }

        private static string ConvertId(string id)
        {
            /*
             * body_blue => blue
             * eyes_two_eyes_1 => two_eyes_1
             * mouth_mouth_01 => mouth_01
             */
            var index = id.IndexOf('_');
            return id.Substring(index + 1);
        }
    }
}
