using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "ScriptableObjects/TerrainType")]

public class TerrainType : ScriptableObject
{
    public int minWidth;
    public int maxWidth;
    public int minLength;
    public int maxLength;

    public int minCountOnMap;
    public int maxCountOnMap;

    public TerrainType[] combinableTerrains;

    public TerrainComposabilities composability;

    public Material material;

    public Sprite image;
}