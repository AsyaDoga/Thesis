
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TerrainManager : MonoBehaviour
{
    public TerrainType[] baseEnvironments;
    public TerrainType[] optionalEnvironments;
    public TerrainType[] mostlyOptionalEnvironments;
    public TerrainType[] nonStandaloneEnvironments;
    public TerrainType[] buildings;
    public TerrainType[] ruins;

    // Probabilities of different kinds of environments being a base environment
    private const float baseAsBaseProb = 0.6f; 
    private const float optionalAsBaseProb = 0.3f;
    private const float mostlyOptionalAsBaseProb = 0.1f;
    
    // Probability of having a second terrain type on top of it
    private const float secondTerrainProb = 0.5f;

    // Probability of having a third terrain type on top of it
    private const float thirdTerrainProb = 0.5f;

    public Terrain CreateATerrain(List<TerrainType> forbiddenTerrains)
    {
        TerrainType baseTerrain = ChooseBaseTerrain(forbiddenTerrains);
        TerrainType secondTerrain = null;
        TerrainType thirdTerrain = null;

        if (IsThereASecondTerrain())
        {
            secondTerrain = ChooseAdditionalTerrain(baseTerrain, forbiddenTerrains);

            if (IsThereAThirdTerrain() && secondTerrain != null && secondTerrain.composability != TerrainComposabilities.NON_STANDALONE_ENVIRONMENT)
            {
                thirdTerrain = ChooseAdditionalTerrain(secondTerrain, forbiddenTerrains);
            }
        }

        ArrayList arrayList = new ArrayList{baseTerrain, secondTerrain, thirdTerrain};

        return new Terrain(Random.Range(baseTerrain.minWidth, baseTerrain.maxWidth),
                            Random.Range(baseTerrain.minLength, baseTerrain.maxLength),
                            0, arrayList, baseTerrain.material);
    }

    private TerrainType ChooseBaseTerrain(List<TerrainType> forbiddenTerrains)
    {
        float randProb = Random.Range(0, 100) / 100f;
        List<TerrainType> list1 = new List<TerrainType>(baseEnvironments).Except(forbiddenTerrains).ToList();
        List<TerrainType> list2 = new List<TerrainType>(optionalEnvironments).Except(forbiddenTerrains).ToList();
        List<TerrainType> list3 = new List<TerrainType>(mostlyOptionalEnvironments).Except(forbiddenTerrains).ToList();

        if (randProb < baseAsBaseProb && list1.Count > 0)
        {
            return list1[Random.Range(0, list1.Count)];
        }
        else if (randProb < optionalAsBaseProb + baseAsBaseProb && list2.Count > 0)
        {
            return list2[Random.Range(0, list2.Count)];
        }
        else if (list3.Count > 0)
        {
            return list3[Random.Range(0, list3.Count)];
        }
        else return ChooseBaseTerrain(forbiddenTerrains);
    }

    private bool IsThereASecondTerrain()
    {
        return Random.Range(0, 100) / 100f < secondTerrainProb;
    }

    private TerrainType ChooseAdditionalTerrain(TerrainType baseTerrain, List<TerrainType> forbiddenTerrains)
    {
        List<TerrainType> list = new List<TerrainType>(baseTerrain.combinableTerrains).Except(forbiddenTerrains).ToList();

        if (list.Count > 0) 
            return list[Random.Range(0, list.Count)];

        return null;
    }

    private bool IsThereAThirdTerrain()
    {
        return Random.Range(0, 100) / 100f < thirdTerrainProb;
    }

}