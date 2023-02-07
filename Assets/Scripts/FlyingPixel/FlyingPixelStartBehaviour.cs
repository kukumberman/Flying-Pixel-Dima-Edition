using FlyingPixel.Enums;
using UnityEngine;

public class FlyingPixelStartBehaviour : MonoBehaviour
{
    [SerializeField] public TextAsset Config;
    [SerializeField] public bool OverrideInitialState;
    [SerializeField] public StateType InitialState;
}
