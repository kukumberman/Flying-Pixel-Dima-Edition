using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WindowStateButton : MonoBehaviour
{
    [SerializeField] private BaseWindow window = null;
    [SerializeField] private Button button = null;
    [Space]
    [SerializeField] private bool isActive = false;
    [SerializeField] private bool isImmediately = false;

    private void Awake()
    {
        button.onClick.AddListener(() => window.ChangeState(isActive, isImmediately));
    }
}
