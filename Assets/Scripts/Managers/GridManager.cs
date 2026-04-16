using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class GridManager : MonoBehaviour
{
    [SerializeField] GridUI gridUI;
    [SerializeField] GameObject terrainManagerPrefab;

    TerrainManager terrainManager;

    LinkedList<Sizes> availableAreasList;
    ArrayList pieces;
    List<TerrainType> forbiddenTerrains;
    Dictionary<TerrainType, int> terrainTypeCounts;

    const int GRID_LENGTH = 100;
    const int GRID_WIDTH = 100;
    const float PIECE_MULTIPLIER = 5.55f; // for table size 18x18 inches

    float fullArea;

    public void Initialize()
    {
        Reset();

        if(terrainManager == null)
            terrainManager = Utility.Instance.CreateObject(terrainManagerPrefab).GetComponent<TerrainManager>();

        CreateNewGrid(); 

        //PrintList(availableAreasList);
    }

    public void Reset()
    {
        gridUI.Reset();

        fullArea = 0;
        UpdateTheAvailableAreas();
        pieces = null;
        forbiddenTerrains = new List<TerrainType>();
        terrainTypeCounts = new Dictionary<TerrainType, int>();
    }

    /// <summary>
    /// Creates the new grid from scratch
    /// </summary>
    public void CreateNewGrid()
    {
        int cntr = 0;
        while (!IsTheGridFullEnough() && cntr < 100)
        {
            ChooseNewPiece();
            cntr++;
        }
        Debug.Log(GetFullPercentage() + " " + cntr);

        gridUI.Initialize(GRID_LENGTH, GRID_WIDTH, pieces);
    }

    void ChooseNewPiece()
    {
        //PrintList(availableAreasList);
        bool aPieceFound = false;

        Terrain terrain = terrainManager.CreateATerrain(forbiddenTerrains);

        foreach (TerrainType tt in terrain.terrainTypes)
        {
            if (!tt) continue;
            if (!terrainTypeCounts.ContainsKey(tt))terrainTypeCounts.Add(tt, 0);
            terrainTypeCounts[tt] += 1;
            if (tt != null && terrainTypeCounts.ContainsKey(tt) && tt.maxCountOnMap == terrainTypeCounts[tt])
                forbiddenTerrains.Add(tt);
        }
            
        float randomWidth = terrain.width * PIECE_MULTIPLIER;
        float randomLength = terrain.length * PIECE_MULTIPLIER;
        //Debug.Log(randomWidth + " " + randomLength);

        ArrayList leftPieces = new ArrayList(availableAreasList);

        float availableWidth  = -1;
        float availableLength  = -1;
        int minWidth = ((TerrainType)terrain.terrainTypes[0]).minWidth;
        int minLength = ((TerrainType)terrain.terrainTypes[0]).minLength;
        int maxWidth = ((TerrainType)terrain.terrainTypes[0]).maxWidth;
        int maxLength = ((TerrainType)terrain.terrainTypes[0]).maxLength;

        int randomIndex = Random.Range(0, leftPieces.Count - 1);
        leftPieces.Remove(randomIndex);
        Sizes availableA = new Sizes();

        while (!aPieceFound)
        {
            Sizes availableArea =  availableAreasList.ElementAt(randomIndex);
            if (availableArea.hor_end - availableArea.hor_start >= randomWidth &&
                availableArea.ver_end - availableArea.ver_start >= randomLength)
            {
                float hor_start = Random.Range(availableArea.hor_start, availableArea.hor_end - randomWidth);
                float ver_start = Random.Range(availableArea.ver_start, availableArea.ver_end - randomLength);
                AddNewPiece(new MapPiece(new Sizes(hor_start, hor_start + randomWidth, ver_start, ver_start + randomLength), terrain));
                aPieceFound = true; 
            }
            else
            {
                if (leftPieces.Count <= 0)
                {
                    // if the min sizesof the piece does not fit any available area
                    if (minWidth > availableWidth || minLength > availableLength)
                    {
                        foreach (TerrainType tt in terrain.terrainTypes)
                            if (tt)
                                terrainTypeCounts.Remove(tt);
                        ChooseNewPiece();
                        return;
                    }

                   // Debug.Log(maxWidth + "   ++  " + maxLength);

                    randomWidth = Random.Range(minWidth, availableWidth) * PIECE_MULTIPLIER;
                    randomLength = Random.Range(minLength, availableLength) * PIECE_MULTIPLIER;

                    leftPieces.Add(availableA);
                    // Debug.Log(minWidth + "   --  " + maxWidth);

                    //leftPieces = new ArrayList(availableAreasList);
                }
                else
                {
                    if (minWidth <= (availableArea.hor_end - availableArea.hor_start) / PIECE_MULTIPLIER &&
                        minLength <= (availableArea.ver_end - availableArea.ver_start) / PIECE_MULTIPLIER)
                    {
                        availableWidth = Mathf.Min(maxWidth, availableArea.hor_end - availableArea.hor_start) / PIECE_MULTIPLIER;
                        availableLength = Mathf.Min(maxLength, availableArea.ver_end - availableArea.ver_start) / PIECE_MULTIPLIER;
                       // Debug.Log("----- " + availableWidth + " " + availableLength);
                        availableA = availableArea;
                    }

                    randomIndex = Random.Range(0, leftPieces.Count - 1);
                    leftPieces.RemoveAt(randomIndex);
                }
            }
        }
    }

    void AddNewPiece(MapPiece newPiece)
    {
        if (pieces == null)
            pieces = new ArrayList();

        pieces.Add(newPiece);
        UpdateTheAvailableAreas(newPiece.sizes);

        fullArea += (newPiece.sizes.ver_end - newPiece.sizes.ver_start) * (newPiece.sizes.hor_end - newPiece.sizes.hor_start);
       // Debug.Log(newPiece.ver_start + " " + newPiece.ver_end + " " + newPiece.hor_start + " " + newPiece.hor_end);
    }

    void UpdateTheAvailableAreas()
    {
        availableAreasList = new LinkedList<Sizes>();
        availableAreasList.AddLast(new Sizes()
        {
            hor_start = 0,
            hor_end = GRID_WIDTH,
            ver_start = 0,
            ver_end = GRID_LENGTH
        });     
    }
    void UpdateTheAvailableAreas(Sizes pieceSizes)
    {
        LinkedListNode<Sizes> currentNode = availableAreasList.First;
        int i = 0;
        while (currentNode != null)
        {
            Sizes currentVal = currentNode.Value;
            if (AreOverlapping(currentVal, pieceSizes))
            {
                LinkedListNode<Sizes> willBeRemovedNode = currentNode;

                //Debug.Log("overlapping " + i);

                LinkedListNode<Sizes> newNode = null;

                // REGION A
                if (pieceSizes.ver_start > currentVal.ver_start)
                {
                    newNode = availableAreasList.AddAfter(currentNode, new Sizes()
                    {
                        hor_start = currentVal.hor_start,
                        hor_end = currentVal.hor_end,
                        ver_start = currentVal.ver_start,
                        ver_end = pieceSizes.ver_start
                    });

                    currentNode = UpdateCurrentNode(currentNode, newNode, willBeRemovedNode);
                }

                // REGION B
                if (pieceSizes.hor_start > currentVal.hor_start)
                {
                    newNode = availableAreasList.AddAfter(currentNode, new Sizes()
                    {
                        hor_start = currentVal.hor_start,
                        hor_end = pieceSizes.hor_start,
                        ver_start = currentVal.ver_start,
                        ver_end = currentVal.ver_end
                    });

                    currentNode = UpdateCurrentNode(currentNode, newNode, willBeRemovedNode);
                }

                // REGION C
                if (pieceSizes.ver_end < currentVal.ver_end)
                {
                    newNode = availableAreasList.AddAfter(currentNode, new Sizes()
                    {
                        hor_start = currentVal.hor_start,
                        hor_end = currentVal.hor_end,
                        ver_start = pieceSizes.ver_end,
                        ver_end = currentVal.ver_end
                    });

                    currentNode = UpdateCurrentNode(currentNode, newNode, willBeRemovedNode);
                }

                // REGION D
                if (pieceSizes.hor_end < currentVal.hor_end)
                {
                    newNode = availableAreasList.AddAfter(currentNode, new Sizes()
                    {
                        hor_start = pieceSizes.hor_end,
                        hor_end = currentVal.hor_end,
                        ver_start = currentVal.ver_start,
                        ver_end = currentVal.ver_end
                    });

                    currentNode = UpdateCurrentNode(currentNode, newNode, willBeRemovedNode);
                }
            }
                
            currentNode = currentNode.Next;
            i++;
        }
    }

    LinkedListNode<Sizes> UpdateCurrentNode(LinkedListNode<Sizes> currentNode, LinkedListNode<Sizes> newNode, LinkedListNode<Sizes> willBeRemovedNode)
    {
        if (willBeRemovedNode == currentNode)
        {
            availableAreasList.Remove(willBeRemovedNode);
        }

        currentNode = newNode;

        LinkedListNode<Sizes> prevNode = currentNode.Previous;
        if (RemoveIncludingNodes(newNode, availableAreasList.First) && currentNode != availableAreasList.First) currentNode = prevNode;

        return currentNode;
    }
    bool RemoveIncludingNodes(LinkedListNode<Sizes> newNode, LinkedListNode<Sizes> iteratorNode)
    {
        while (iteratorNode != newNode)
        {
            Sizes iterVal = iteratorNode.Value;
            Sizes newVal = newNode.Value;
            //Debug.Log("---------------");
            //Debug.Log(iterVal.hor_start + " < " + newVal.hor_start + "   " + iterVal.hor_end + " > " + newVal.hor_end);
            //Debug.Log(iterVal.ver_start + " < " + newVal.ver_start + "   " + iterVal.ver_end + " > " + newVal.ver_end);
            if (iterVal.hor_start <= newVal.hor_start && iterVal.hor_end >= newVal.hor_end
                && iterVal.ver_start <= newVal.ver_start && iterVal.ver_end >= newVal.ver_end)
            {
                availableAreasList.Remove(newNode);
                return true;
            }
            else if (newVal.hor_start <= iterVal.hor_start && newVal.hor_end >= iterVal.hor_end
                && newVal.ver_start <= iterVal.ver_start && newVal.ver_end >= iterVal.ver_end)
            {
                LinkedListNode<Sizes> temp = iteratorNode;
                iteratorNode = iteratorNode.Next;
                availableAreasList.Remove(temp);
            }
            else
                iteratorNode = iteratorNode.Next;
        }
        return false;
    }
    bool AreOverlapping(Sizes a, Sizes b)
    {
        if (a.hor_end <= b.hor_start || b.hor_end <= a.hor_start)
            return false;

        if (a.ver_end <= b.ver_start || b.ver_end <= a.ver_start)
            return false;

        return true;
    }

    float GetFullPercentage()
    {
        return fullArea * 100f / (GRID_LENGTH * GRID_WIDTH);
    }

    bool IsTheGridFullEnough()
    {
        return GetFullPercentage() < 60f && GetFullPercentage() > 40f;
    }

    void PrintList(LinkedList<Sizes> list)
    {
        Debug.Log("List -----");
        LinkedListNode<Sizes> currentNode = list.First;
        while (currentNode != null)
        {
            Sizes sizes = currentNode.Value;
            Debug.Log(sizes.hor_start + ", " + sizes.hor_end + " - " + sizes.ver_start + ", " + sizes.ver_end);

            currentNode = currentNode.Next;
        }
        Debug.Log("-----------------");
    }
    public struct Sizes
    {
        public float hor_start;
        public float hor_end;
        public float ver_start;
        public float ver_end;

        public Sizes(float hor_start, float hor_end, float ver_start, float ver_end)
        {
            this.hor_start = hor_start;
            this.hor_end = hor_end;
            this.ver_start = ver_start;
            this.ver_end = ver_end;
        }

    }

    public struct MapPiece
    {
        public Sizes sizes;
        public Terrain terrain;

        public MapPiece(Sizes sizes, Terrain terrain)
        {
            this.sizes = sizes;
            this.terrain = terrain;
        }
    }
}


