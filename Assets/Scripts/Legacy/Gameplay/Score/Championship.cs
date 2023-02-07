using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Championship : MonoBehaviour
{
    public event System.Action<int> OnAmountChanged;

    [SerializeField] private float speed = 1;

    private float elapsedTime = 0;

    private int amountValue = 0;

    private bool isMoving = true;

    private EndWindow endWindow = null;
    private PlayerCollision playerCollision = null;

    private ScoreManager scoreManager = null;

    private void Awake()
    {
        endWindow = FindObjectOfType<EndWindow>();

        playerCollision = FindObjectOfType<PlayerCollision>();

        scoreManager = FindObjectOfType<ScoreManager>();
    }

    private void OnEnable()
    {
        endWindow.OnGameContinued += OnGameContinued;

        playerCollision.OnBladeCollision += OnBladeCollision;
    }

    private void OnDisable()
    {
        endWindow.OnGameContinued -= OnGameContinued;

        playerCollision.OnBladeCollision -= OnBladeCollision;
    }

    private void Update()
    {
        if (!isMoving) return;

        elapsedTime += speed * Time.deltaTime;

        int value = Mathf.FloorToInt(elapsedTime);

        if (amountValue != value)
        {
            amountValue = value;

            OnAmountChanged?.Invoke(amountValue);
        }
    }

    private void OnBladeCollision()
    {
        isMoving = false;

        scoreManager.SetValue(amountValue);
    }

    private void OnGameContinued()
    {
        isMoving = true;
    }
}
