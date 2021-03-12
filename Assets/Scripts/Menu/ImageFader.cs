using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImageFader : MonoBehaviour
{
    public event System.Action<float> OnGlobalFadeProgress;

    [SerializeField] private float duration = 2;

    private CanvasGroup canvasGroup = null;

    private float percentage01 = 0;
    private float fadeSpeed = 0;
    private bool fadeAllowed = false;

    private float currentValue = 0;
    private int targetValue = 0;

    private System.Action onFadeEnded = null;

    private IEnumerator Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        fadeSpeed = 1f / duration;

        Fade(1, true);

        OnGlobalFadeProgress?.Invoke(1);

        yield return new WaitForSeconds(1);

        Fade(0, false);
    }

    public void Fade(int target, bool isImmediately, System.Action onFadeEnd = null)
    {
        // защита от дурака
        targetValue = Mathf.Clamp(target, 0, 1);

        onFadeEnded = onFadeEnd;

        if (!isImmediately)
        {
            currentValue = canvasGroup.alpha;
            percentage01 = 0;
            fadeAllowed = true;
        }
        else
        {
            canvasGroup.alpha = targetValue;
        }
    }

    private void Update()
    {
        if (!fadeAllowed) return;

        percentage01 += fadeSpeed * Time.deltaTime;

        canvasGroup.alpha = Mathf.Lerp(currentValue, targetValue, percentage01);

        OnGlobalFadeProgress?.Invoke(canvasGroup.alpha);

        if (percentage01 >= 1)
        {
            fadeAllowed = false;

            onFadeEnded?.Invoke();
        }
    }
}
