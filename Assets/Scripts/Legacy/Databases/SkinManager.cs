using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveableCollection
{
    public string SelectedItemID;
    public List<string> OwnedItemsIDs = new List<string>();
}

public class SkinManager : MonoBehaviour
{
    [System.Serializable]
    private class SaveData
    {
        public SaveableCollection[] SkinParts = null;

        public SaveData(int partsCount)
        {
            SkinParts = new SaveableCollection[partsCount];

            // it is necessary to initialize each element!

            for (int i = 0; i < SkinParts.Length; i++)
            {
                SkinParts[i] = new SaveableCollection();
            }
        }
    }

    public class OnSkinChangedEventArgs
    {
        public SkinItem[] SkinItems { get; }

        public OnSkinChangedEventArgs(SkinItem[] skinItems)
        {
            SkinItems = skinItems;
        }
    }

    public event System.Action<OnSkinChangedEventArgs> OnSkinChanged;

    private SaveData saveData = null;

    [SerializeField] private SkinItem[] skinItems = null;

    private SkinDatabase skinDatabase = null;

    private SaveBehaviour saveBehaviour = null;

    private void Awake()
    {
        saveBehaviour = GetComponent<SaveBehaviour>();

        Storage storage = FindObjectOfType<Storage>();

        skinDatabase = storage.SkinDatabase;

        Load();
    }

    private void Start()
    {
        ForceEvent();
    }

    public bool IsItemUnlocked(string id, int partIndex)
    {
        return saveData.SkinParts[partIndex].OwnedItemsIDs.Contains(id);
    }

    public bool IsItemSelected(string id, int partIndex)
    {
        return saveData.SkinParts[partIndex].SelectedItemID == id;
    }

    public void AddSkinPart(string id, int partIndex)
    {
        saveData.SkinParts[partIndex].OwnedItemsIDs.Add(id);

        Save();
    }

    public void SelectSkinPart(string id, int partIndex)
    {
        saveData.SkinParts[partIndex].SelectedItemID = id;

        skinDatabase.Items[partIndex].GetItem(id, ref skinItems[partIndex]);

        ForceEvent();

        Save();
    }

    private void ForceEvent()
    {
        OnSkinChanged?.Invoke(new OnSkinChangedEventArgs(skinItems));
    }

    private void Save()
    {
        Debug.Log("saved skin data");

        saveBehaviour.Save(saveData);
    }

    private void Load()
    {
        if (saveBehaviour.Load(ref saveData))
        {
            // to do:
            // итерировать каждый предмет и если такой "is unlocked by default" - добавить в сохранение
            // это нужно при обновлении (добавлении нового контента)
            // иначе игроку не добавится новые предметы которые доступны по умолчанию

            PopulateUnlockedIntoSave();

            Debug.Log("loaded skin data");
        }
        else
        {
            PopulateStartValues();
            Save();
        }

        PopulateSkins();
    }

    private void PopulateStartValues()
    {
        int length = skinDatabase.Items.Length;

        saveData = new SaveData(length);

        for (int i = 0; i < length; i++)
        {
            SkinPartDatabase db = skinDatabase.Items[i];

            SaveableCollection part = saveData.SkinParts[i];

            for (int j = 0; j < db.Items.Length; j++)
            {
                SkinItem item = db.Items[j];

                if (item.IsUnlockedByDefault)
                {
                    part.OwnedItemsIDs.Add(item.Id);

                    if (string.IsNullOrEmpty(part.SelectedItemID))
                    {
                        part.SelectedItemID = item.Id;
                    }
                }
            }
        }
    }

    private void PopulateUnlockedIntoSave()
    {
        int length = skinDatabase.Items.Length;

        for (int i = 0; i < length; i++)
        {
            SkinPartDatabase db = skinDatabase.Items[i];

            SaveableCollection part = saveData.SkinParts[i];

            for (int j = 0; j < db.Items.Length; j++)
            {
                SkinItem item = db.Items[j];

                if (item.IsUnlockedByDefault)
                {
                    if (!part.OwnedItemsIDs.Contains(item.Id))
                    {
                        part.OwnedItemsIDs.Add(item.Id);
                    }
                }
            }
        }
    }

    private void PopulateSkins()
    {
        int length = saveData.SkinParts.Length;

        skinItems = new SkinItem[length];

        for (int i = 0; i < length; i++)
        {
            string id = saveData.SkinParts[i].SelectedItemID;

            if (skinDatabase.Items[i].GetItem(id, ref skinItems[i]))
            {
                // successfully
            }
            else
            {
                Debug.LogError("shit happens");
            }
        }
    }
}
