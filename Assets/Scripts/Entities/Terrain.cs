using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * The class for a built terrain on a map
*/
public class Terrain : MonoBehaviour
{
    public int width;
    public int length;
    public int height;

    public ArrayList terrainTypes;

    public Material material;

    public  Terrain(int width, int length, int height, ArrayList terrainTypes, Material material)
    {
        this.width = width;
        this.length = length;   
        this.height = height;
        this.terrainTypes = terrainTypes;
        this.material = material;
    }
}
