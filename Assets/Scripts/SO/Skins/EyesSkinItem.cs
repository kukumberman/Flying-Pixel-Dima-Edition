using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Eyes Skin Item]", menuName = "SO/DB Items/Eyes Skin Item")]
public class EyesSkinItem : SkinItem
{
    [SerializeField] private Vector3[] pupilsPositions = new Vector3[2];

    public Vector3[] PupilsPositions => pupilsPositions;
}
