using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatedElementUI : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform = null;
    [SerializeField] private bool isInverted = false;
    [SerializeField] private bool isActiveState = true;
    [SerializeField] private Vector2 statePosition = Vector2.zero;

    [Header("Data")]
    [SerializeField] private float duration = 1;
    [SerializeField] private AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector2 startPosition = Vector2.zero;

    private Vector2 targetPosition = Vector2.zero;
    private Vector2 initialPosition = Vector2.zero;

    private bool isAnimating = false;
    private float percentage01 = 0;
    private float speed = 0;

    private void Awake()
    {
        speed = 1f / duration;

        startPosition = isActiveState ? rectTransform.anchoredPosition : statePosition;
    }

    public void ChangeState(bool active, bool isImmediately)
    {
        if (isInverted) active = !active;

        initialPosition = rectTransform.anchoredPosition;

        targetPosition = active ? startPosition : statePosition;

        if (isImmediately)
        {
            rectTransform.anchoredPosition = targetPosition;
        }
        else
        {
            isAnimating = true;
            percentage01 = 0;
        }
    }

    private void Update()
    {
        if (isAnimating)
        {
            percentage01 += speed * Time.deltaTime;

            float smoothPercentage01 = animationCurve.Evaluate(percentage01);

            rectTransform.anchoredPosition = Vector3.Lerp(initialPosition, targetPosition, smoothPercentage01);

            if (percentage01 >= 1)
            {
                isAnimating = false;
            }
        }
    }
}
