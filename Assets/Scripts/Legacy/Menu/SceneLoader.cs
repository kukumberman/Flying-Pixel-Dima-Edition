using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static void LoadScene(int index)
    {
        SceneManager.LoadScene(index);
    }

    public static void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
    }

    public static void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //

    public static AsyncOperation LoadSceneAsync(int index)
    {
        return SceneManager.LoadSceneAsync(index);
    }

    public static AsyncOperation LoadSceneAsync(string name)
    {
        return SceneManager.LoadSceneAsync(name);
    }

    //

    //private static System.Action OnLoaderCallback;

    //public static void LoadSceneRedirect(int targetIndex, int loaderIndex)
    //{
    //    OnLoaderCallback = () =>
    //    {
    //        Object.FindObjectOfType<IntroLoader>().LoadAsync(targetIndex);
    //    };

    //    LoadScene(loaderIndex);
    //}

    //public static void LoaderCallback()
    //{
    //    if (OnLoaderCallback != null)
    //    {
    //        OnLoaderCallback();
    //        OnLoaderCallback = null;
    //    }
    //}
}
