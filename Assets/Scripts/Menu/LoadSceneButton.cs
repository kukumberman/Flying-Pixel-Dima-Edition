using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadSceneButton : MonoBehaviour
{
    [SerializeField] private int sceneIndex = 0;
    [SerializeField] private Button button = null;

    private ImageFader imageFader = null;

    private void Start()
    {
        imageFader = FindObjectOfType<ImageFader>();

        if (imageFader)
        {
            button.onClick.AddListener(LoadSceneAfterFade);
        }
        else
        {
            button.onClick.AddListener(LoadScene);
        }

    }
    
    private void LoadSceneAfterFade()
    {
        imageFader.Fade(1, false, LoadScene);
    }

    private void LoadScene()
    {
        SceneLoader.LoadScene(sceneIndex);
    }
}
