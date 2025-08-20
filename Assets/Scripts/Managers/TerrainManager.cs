
using System.Collections;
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

    public Terrain CreateATerrain()
    {
        TerrainType baseTerrain = ChooseBaseTerrain();
        TerrainType secondTerrain = null;
        TerrainType thirdTerrain = null;

        if (IsThereASecondTerrain())
        {
            secondTerrain = ChooseAdditionalTerrain(baseTerrain);

            if (IsThereAThirdTerrain() && secondTerrain.combinableTerrains.Length > 0 && secondTerrain.composability != TerrainComposabilities.NON_STANDALONE_ENVIRONMENT)
            {
                thirdTerrain = ChooseAdditionalTerrain(secondTerrain);
            }
        }

        ArrayList arrayList = new ArrayList{baseTerrain, secondTerrain, thirdTerrain};

        return new Terrain(Random.Range(baseTerrain.minWidth, baseTerrain.maxWidth),
                            Random.Range(baseTerrain.minLength, baseTerrain.maxLength),
                            0, arrayList, baseTerrain.material);
    }

    private TerrainType ChooseBaseTerrain()
    {
        float randProb = Random.Range(0, 100) / 100f;
        if (randProb < baseAsBaseProb)
        {
            return baseEnvironments[Random.Range(0, baseEnvironments.Length)];
        }
        else if (randProb < optionalAsBaseProb + baseAsBaseProb)
        {
            return optionalEnvironments[Random.Range(0, optionalEnvironments.Length)];
        }
        else 
        {
            return mostlyOptionalEnvironments[Random.Range(0, mostlyOptionalEnvironments.Length)];
        }
    }

    private bool IsThereASecondTerrain()
    {
        return Random.Range(0, 100) / 100f < secondTerrainProb;
    }

    private TerrainType ChooseAdditionalTerrain(TerrainType baseTerrain)
    {
        TerrainType randTerrain = baseTerrain.combinableTerrains[Random.Range(0, baseTerrain.combinableTerrains.Length)];

        return randTerrain;
    }

    private bool IsThereAThirdTerrain()
    {
        return Random.Range(0, 100) / 100f < thirdTerrainProb;
    }

}