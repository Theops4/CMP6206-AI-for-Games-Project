using UnityEngine;

public class Agent : MonoBehaviour
{
    public Grid_Astar grid;
    public Transform home;

    private StateManager sm = new StateManager();

    private void Start()
    {
        ChangeState(new WalkState(this));
    }

    private void Update()
    {
        sm.Update();
    }

    public void ChangeState(State newState)
    {
        sm.ChangeState(newState);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("FOOD"))
        {
            ChangeState(new EatState(this));
        }

        if (collision.gameObject.CompareTag("Wall") && sm.CurrentState is not HomeState)
        {
            ChangeState(new WalkState(this));
        }
    }
}
