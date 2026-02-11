using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class GridManager : MonoBehaviour
{
    public GridUI gridUI;

    private LinkedList<Sizes> availableAreasList;
    private Sizes[] availableAreas;
    private const int GRID_LENGTH = 100;
    private const int GRID_WIDTH = 100;
    private const int PIECE_MULTIPLIER = 5;

    private ArrayList pieces;
    private int fullArea;

    private TerrainManager terrainManager;
    public GameObject terrainManagerPrefab;

    public void Initialize()
    {
        Reset();

        /*ChooseNewPiece();
        ChooseNewPiece();*/

        terrainManager = Utility.Instance.CreateObject(terrainManagerPrefab).GetComponent<TerrainManager>();

        CreateNewGrid(); // FOR TESTING

        //PrintList(availableAreasList);
    }

    public void Reset()
    {
        gridUI.Reset();

        fullArea = 0;
        UpdateTheAvailableAreas();
        pieces = null;
    }

    public void CreateNewGrid()
    {
        //Reset();

        int cntr = 0;
        while (!IsTheGridFullEnough() && cntr < 100)
        {
            ChooseNewPiece();
            cntr++;
        }
        Debug.Log(GetFullPercentage() + " " + cntr);

        gridUI.Initialize(GRID_LENGTH, GRID_WIDTH, pieces);
    }

    private void ChooseNewPiece()
    {
        bool aPieceFound = false;

        Terrain terrain = terrainManager.CreateATerrain();
        int randomWidth = terrain.width * PIECE_MULTIPLIER;
        int randomLength = terrain.length * PIECE_MULTIPLIER;

        ArrayList leftPieces = new ArrayList();
        for (int i = 0; i < availableAreas.Length; i++) leftPieces.Add(i);
       
        int maxWidth = int.MaxValue;
        int maxLength = int.MaxValue;

        int randomIndex = Random.Range(0, leftPieces.Count - 1);
        leftPieces.Remove(randomIndex);

        while (!aPieceFound)
        {
            Sizes availableArea = availableAreas[randomIndex];
            if (availableArea.hor_end - availableArea.hor_start >= randomWidth &&
                availableArea.ver_end - availableArea.ver_start >= randomLength)
            {
                int hor_start = Random.Range(availableArea.hor_start, availableArea.hor_end - randomWidth);
                int ver_start = Random.Range(availableArea.ver_start, availableArea.ver_end - randomLength);
                AddNewPiece(new MapPiece(new Sizes(hor_start, hor_start + randomWidth, ver_start, ver_start + randomLength), terrain));
                aPieceFound = true; 
            }
            else
            {
                if (leftPieces.Count <= 0)
                {
                    // TODO DEBUG HERE
                    int minWidth = ((TerrainType)terrain.terrainTypes[0]).minWidth;
                    int minLength = ((TerrainType)terrain.terrainTypes[0]).minLength;

                    Debug.Log(randomWidth + "   ++  " + randomLength);

                    randomWidth = Random.Range(minWidth, maxWidth) * PIECE_MULTIPLIER;
                    randomLength = Random.Range(minLength, maxLength) * PIECE_MULTIPLIER;

                    Debug.Log(minWidth + "   --  " + maxWidth);

                    for (int i = 0; i < availableAreas.Length; i++) leftPieces.Add(i);
                }
                else
                {
                    maxWidth = Mathf.Min(maxWidth, availableArea.hor_end - availableArea.hor_start);
                    maxLength = Mathf.Min(maxLength, availableArea.ver_end - availableArea.ver_start);

                    randomIndex = Random.Range(0, leftPieces.Count - 1);
                    leftPieces.RemoveAt(randomIndex);
                }
            }
        }
    }

    private void AddNewPiece(MapPiece newPiece)
    {
        if (pieces == null)
            pieces = new ArrayList();

        pieces.Add(newPiece);
        UpdateTheAvailableAreas(newPiece.sizes);

        fullArea += (newPiece.sizes.ver_end - newPiece.sizes.ver_start) * (newPiece.sizes.hor_end - newPiece.sizes.hor_start);
       // Debug.Log(newPiece.ver_start + " " + newPiece.ver_end + " " + newPiece.hor_start + " " + newPiece.hor_end);
    }

    private void UpdateTheAvailableAreas()
    {
        availableAreasList = new LinkedList<Sizes>();
        availableAreasList.AddLast(new Sizes()
        {
            hor_start = 0,
            hor_end = GRID_WIDTH,
            ver_start = 0,
            ver_end = GRID_LENGTH
        });
        
        availableAreas = availableAreasList.ToArray();
    }
    private void UpdateTheAvailableAreas(Sizes pieceSizes)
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

        availableAreas = availableAreasList.ToArray();
    }

    private LinkedListNode<Sizes> UpdateCurrentNode(LinkedListNode<Sizes> currentNode, LinkedListNode<Sizes> newNode, LinkedListNode<Sizes> willBeRemovedNode)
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
    private bool RemoveIncludingNodes(LinkedListNode<Sizes> newNode, LinkedListNode<Sizes> iteratorNode)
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
    private bool AreOverlapping(Sizes a, Sizes b)
    {
        if (a.hor_end <= b.hor_start || b.hor_end <= a.hor_start)
            return false;

        if (a.ver_end <= b.ver_start || b.ver_end <= a.ver_start)
            return false;

        return true;
    }

    public float GetFullPercentage()
    {
        return fullArea * 100f / (GRID_LENGTH * GRID_WIDTH);
    }

    private bool IsTheGridFullEnough()
    {
        return GetFullPercentage() < 60f && GetFullPercentage() > 40f;
    }

    private void PrintList(LinkedList<Sizes> list)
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
        public int hor_start;
        public int hor_end;
        public int ver_start;
        public int ver_end;

        public Sizes(int hor_start, int hor_end, int ver_start, int ver_end)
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


