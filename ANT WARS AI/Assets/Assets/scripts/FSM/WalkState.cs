using UnityEngine;


public class WalkState : State
{
    private Animation animationComponent;
    private int count = 0;
    private int directioncount = 0;
    Agent owner;
    private Vector3 movementDirection;

    public WalkState(Agent owner)
    {
        this.owner = owner;
        animationComponent = owner.GetComponent<Animation>();
    }

    public override void Enter()
    {
        Debug.Log("Entering Walk State");
        count = 0;
        animationComponent.Play("Take 001");
        SetRandomDirection();

    }
    public override void Execute()
    {
        
        count++;
        if (count > 150)
        {
            
            animationComponent.Stop("Take 001");
            count = 0;
            animationComponent.Play("Take 001");
        }
        directioncount++;
        if (directioncount > 1000)
        {
            SetRandomDirection();
            directioncount = 0;
        }

        owner.transform.Translate(movementDirection * Time.deltaTime,Space.World);
        owner.transform.rotation = Quaternion.LookRotation(movementDirection) * Quaternion.Euler(0f, 90f, 0f);
    }
    public override void Exit()
    {
        Debug.Log("Exiting Walk State");
    }

    private void SetRandomDirection()
    {
        float randomAngle = Random.Range(0f, 360f);

        movementDirection = new Vector3( Mathf.Cos(randomAngle * Mathf.Deg2Rad), 0f, Mathf.Sin(randomAngle * Mathf.Deg2Rad));
    }
}
