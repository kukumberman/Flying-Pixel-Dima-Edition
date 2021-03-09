using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Skin Database]", menuName = "SO/DB/Skin Database")]
public class SkinDatabase : ScriptableObject
{
    [Header("Parts")]
    [SerializeField] private SkinPartDatabase body = null;
    [SerializeField] private SkinPartDatabase eyes = null;
    [SerializeField] private SkinPartDatabase mouth = null;

    public SkinPartDatabase Body => body;
    public SkinPartDatabase Eyes => eyes;
    public SkinPartDatabase Mouth => mouth;
}
