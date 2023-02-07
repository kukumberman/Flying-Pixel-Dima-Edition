using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [System.Serializable]
    private class SaveData
    {
        public int MaxScore = 0;
    }

    public event System.Action<int> OnScoreLoaded;

    private SaveData saveData = new SaveData();

    private SaveBehaviour saveBehaviour = null;

    private void Awake()
    {
        saveBehaviour = GetComponent<SaveBehaviour>();
    }

    private void Start()
    {
        Load();
    }

    private void Load()
    {
        if (saveBehaviour.Load(ref saveData))
        {
            Debug.Log("max score loaded");
        }

        OnScoreLoaded?.Invoke(saveData.MaxScore);
    }

    public void SetValue(int value)
    {
        if (value > saveData.MaxScore)
        {
            saveData.MaxScore = value;

            saveBehaviour.Save(saveData);
        }
    }
}
