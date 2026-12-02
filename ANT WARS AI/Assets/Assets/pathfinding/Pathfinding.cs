using UnityEngine;
using System.Collections.Generic;

public class Pathfinding : MonoBehaviour
{
    public Transform seeker, target;
    Grid_Astar grid;
    void Awake()
    {
        grid = GetComponent<Grid_Astar>();
    }

    void Update()
    {
       
    }

    public List<Node_Astar> FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Node_Astar startNode = grid.NodefromWorldPoint(startPos);
        Node_Astar targetNode = grid.NodefromWorldPoint(targetPos);
        // Implement A* algorithm here to find the path from startNode to targetNode
        List<Node_Astar> openSet = new List<Node_Astar>();
        HashSet<Node_Astar> closedSet = new HashSet<Node_Astar>();
        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node_Astar currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost || openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost)
                {
                    currentNode = openSet[i];
                }
            }
            openSet.Remove(currentNode);
            closedSet.Add(currentNode);
            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }
            foreach (Node_Astar neighbor in grid.GetNeighbors(currentNode))
            {
                if (!neighbor.walkable || closedSet.Contains(neighbor))
                {
                    continue;
                }
                int newMovementCostToNeighbor = currentNode.gCost + GetDistance(currentNode, neighbor);
                if (newMovementCostToNeighbor < neighbor.gCost || !openSet.Contains(neighbor))
                {
                    neighbor.gCost = newMovementCostToNeighbor;
                    neighbor.hCost = GetDistance(neighbor, targetNode);
                    neighbor.parent = currentNode;
                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }
        return new List<Node_Astar>();
    }


    private List<Node_Astar> RetracePath(Node_Astar startNode, Node_Astar endNode)
    {
        List<Node_Astar> path = new List<Node_Astar>();
        Node_Astar currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        grid.path = path;

        return path;
    }

    int GetDistance(Node_Astar nodeA, Node_Astar nodeB)
    {
        int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);
        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }

}