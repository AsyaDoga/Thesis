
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



    public TerrainType ChooseBaseTerrain()
    {
        float randProb = Random.Range(0, 100) / 100f;
        if (randProb < baseAsBaseProb)
        {
            return baseEnvironments[Random.Range(0, baseEnvironments.Length)];
        }
        else if (randProb < optionalAsBaseProb)
        {
            return optionalEnvironments[Random.Range(0, baseEnvironments.Length)];
        }
        else 
        {
            return mostlyOptionalEnvironments[Random.Range(0, baseEnvironments.Length)];
        }
    }

    public bool ChooseWhetherToAddASecondTerrain()
    {
        return Random.Range(0, 100) / 100f < secondTerrainProb;
    }
}