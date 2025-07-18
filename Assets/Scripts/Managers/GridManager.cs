using System.Collections.Generic;
using System.Drawing;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    private LinkedList<Sizes> list;
    private int grid_length = 10;
    private int grid_width = 10;

    public void Start()
    {
        UpdateTheList(2,4,5,7);
        PrintList();
        //UpdateTheList(7,9, 6, 8);
        UpdateTheList(1, 2, 1, 2);
        PrintList();
    }
    private void UpdateTheList(int piece_hor_start, int piece_hor_end, int piece_ver_start, int piece_ver_end)
    {
        if (list == null)
            list = new LinkedList<Sizes>();

        if (list.Count == 0)
        {
            // REGION A
            if (piece_ver_start > 0)
            list.AddLast(new Sizes() { 
                hor_start = 0,
                hor_end = grid_width,
                ver_start = 0,
                ver_end = piece_ver_start
            });
            // REGION B
            if (piece_hor_start > 0)
            list.AddLast(new Sizes()
            {
                hor_start = 0,
                hor_end = piece_hor_start,
                ver_start = 0,
                ver_end = grid_length
            });
            // REGION C
            if (piece_ver_end < grid_length)
            list.AddLast(new Sizes()
            {
                hor_start = 0,
                hor_end = grid_width,
                ver_start = piece_ver_end,
                ver_end = grid_length
            });
            // REGION D
            if (piece_hor_end < grid_width)
            list.AddLast(new Sizes()
            {
                hor_start = piece_hor_end,
                hor_end = grid_width,
                ver_start = 0,
                ver_end = grid_length
            });
        }
        else
        {
            LinkedListNode<Sizes> currentNode = list.First;
            int i = 0;
            while (currentNode != null)
            {

                Sizes currentVal = currentNode.Value;
                if (AreOverlapping(currentVal, new Sizes() {hor_start = piece_hor_start, hor_end = piece_hor_end, ver_start = piece_ver_start, ver_end = piece_ver_end}))
                {
                    LinkedListNode<Sizes> willBeRemovedNode = currentNode;

                    Debug.Log("overlapping " + i);

                    LinkedListNode<Sizes> newNode = null;

                    // REGION A
                    if (piece_ver_start > currentVal.ver_start)
                    {
                        newNode = list.AddAfter(currentNode, new Sizes()
                        {
                            hor_start = currentVal.hor_start,
                            hor_end = currentVal.hor_end,
                            ver_start = currentVal.ver_start,
                            ver_end = piece_ver_start
                        });

                        /*if (willBeRemovedNode == currentNode)
                        {
                            list.Remove(willBeRemovedNode);
                            currentNode = newNode;
                        }*/

                        LinkedListNode<Sizes> prevNode = currentNode.Previous;
                        if (RemoveIncludingNodes(newNode, list.First) && currentNode != list.First) currentNode = prevNode;
                    }

                    // REGION B
                    if (piece_hor_start > currentVal.hor_start)
                    {
                        newNode = list.AddAfter(currentNode, new Sizes()
                        {
                            hor_start = currentVal.hor_start,
                            hor_end = piece_hor_start,
                            ver_start = currentVal.ver_start,
                            ver_end = currentVal.ver_end
                        });

                        /*if (willBeRemovedNode == currentNode)
                        {
                            list.Remove(willBeRemovedNode);
                            currentNode = newNode;
                        }*/
                        LinkedListNode<Sizes> prevNode = currentNode.Previous;
                        Debug.Log(currentNode.Value.hor_start);
                        if (RemoveIncludingNodes(newNode, list.First) && currentNode != list.First) currentNode = prevNode;
                        Debug.Log(currentNode.Value.hor_start);

                    }

                    // REGION C
                    if (piece_ver_end < currentVal.ver_end)
                    {
                        newNode = list.AddAfter(currentNode, new Sizes()
                        {
                            hor_start = currentVal.hor_start,
                            hor_end = currentVal.hor_end,
                            ver_start = piece_ver_end,
                            ver_end = currentVal.ver_end
                        });

                        /*if (willBeRemovedNode == currentNode)
                        {
                            list.Remove(willBeRemovedNode);
                            currentNode = newNode;
                        }*/
                        LinkedListNode<Sizes> prevNode = currentNode.Previous;
                        if (RemoveIncludingNodes(newNode, list.First) && currentNode != list.First) currentNode = prevNode;
                    }

                    // REGION D
                    if (piece_hor_end < currentVal.hor_end)
                    {
                        newNode = list.AddAfter(currentNode, new Sizes()
                        {
                            hor_start = piece_hor_end,
                            hor_end = currentVal.hor_end,
                            ver_start = currentVal.ver_start,
                            ver_end = currentVal.ver_end
                        });

                        /*if (willBeRemovedNode == currentNode)
                        {
                            list.Remove(willBeRemovedNode);
                            currentNode = newNode;
                        }*/
                        LinkedListNode<Sizes> prevNode = currentNode.Previous;
                        if (RemoveIncludingNodes(newNode, list.First) && currentNode != list.First) currentNode = prevNode;
                    }
                }
                
                currentNode = currentNode.Next;
                i++;
            }
        }
    }

    private bool RemoveIncludingNodes(LinkedListNode<Sizes> newNode, LinkedListNode<Sizes> iteratorNode)
    {
        while (iteratorNode != newNode)
        {
            Sizes iterVal = iteratorNode.Value;
            Sizes newVal = newNode.Value;
            Debug.Log("---------------");
            Debug.Log(iterVal.hor_start + " < " + newVal.hor_start + "   " + iterVal.hor_end + " > " + newVal.hor_end);
            Debug.Log(iterVal.ver_start + " < " + newVal.ver_start + "   " + iterVal.ver_end + " > " + newVal.ver_end);
            if (iterVal.hor_start <= newVal.hor_start && iterVal.hor_end >= newVal.hor_end
                && iterVal.ver_start <= newVal.ver_start && iterVal.ver_end >= newVal.ver_end)
            {
                Debug.Log("AA");
                
                list.Remove(newNode);
                return true;
            }
            else if (newVal.hor_start <= iterVal.hor_start && newVal.hor_end >= iterVal.hor_end
                && newVal.ver_start <= iterVal.ver_start && newVal.ver_end >= iterVal.ver_end)
            {
                Debug.Log("BB");

                LinkedListNode<Sizes> temp = iteratorNode;
                iteratorNode = iteratorNode.Next;
                list.Remove(temp);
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

    private void PrintList()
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
    private struct Sizes
    {
        public int hor_start;
        public int hor_end;
        public int ver_start;
        public int ver_end;
    }
}


