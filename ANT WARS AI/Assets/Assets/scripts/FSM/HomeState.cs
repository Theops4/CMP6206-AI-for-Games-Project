using System.Collections.Generic;
using UnityEngine;

public class HomeState : State
{
    private readonly Agent owner;
    private readonly Animation animationComponent;

    private List<Node_Astar> path;
    private int pathIndex;
    private const float MovementSpeed = 2f;

    public HomeState(Agent owner)
    {
        this.owner = owner;
        animationComponent = owner.GetComponent<Animation>();
    }

    public override void Enter()
    {
        Debug.Log("Entering Home State");

        animationComponent.Play("Take 001");

        Pathfinding pathfinding = owner.grid.GetComponent<Pathfinding>();

        path = pathfinding.FindPath(
            owner.transform.position,
            owner.home.position);

        pathIndex = 0;
    }

    public override void Execute()
    {
        if (path == null || path.Count == 0)
        {
            Debug.LogWarning("No path found to home.");
            return;
        }

        if (pathIndex >= path.Count)
        {
            Debug.Log("Agent reached home.");
            return;
        }

        Vector3 targetPosition = path[pathIndex].worldPosition;
        targetPosition.y = owner.transform.position.y;

        Vector3 direction = targetPosition - owner.transform.position;

        if (direction.magnitude < 0.1f)
        {
            pathIndex++;
            return;
        }

        direction.Normalize();

        owner.transform.position += direction * MovementSpeed * Time.deltaTime;
        owner.transform.rotation =
            Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 90f, 0f);
    }

    public override void Exit()
    {
        Debug.Log("Exiting Home State");
    }
}