using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreLabel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label = null;

    private ScoreManager scoreManager = null;

    private void Awake()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
    }

    private void OnEnable()
    {
        scoreManager.OnScoreLoaded += OnScoreLoaded;
    }

    private void OnDisable()
    {
        scoreManager.OnScoreLoaded -= OnScoreLoaded;
    }

    private void OnScoreLoaded(int maxScore)
    {
        label.text = maxScore.ToString();
    }
}
