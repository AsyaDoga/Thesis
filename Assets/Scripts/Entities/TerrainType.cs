using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/TerrainType")]

public class TerrainType : ScriptableObject
{
    public int minWidth;
    public int maxWidth;
    public int minHeight;
    public int maxHeight;

    public TerrainComposabilities composability;
}