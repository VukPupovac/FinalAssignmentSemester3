using UnityEngine;

public abstract class AIController : MonoBehaviour
{
    protected AIStateMachine stateMachine;

    protected Rigidbody rb;

    protected float movementSpeed;

    public void SetMoveSpeed(float speed)
    {
        movementSpeed = speed;
    }

    protected virtual void Awake()
    {
        stateMachine = new AIStateMachine();
        rb = GetComponent<Rigidbody>();
    }

    protected virtual void Update()
    {
        stateMachine.Update();
    }

    public void ChangeState(AIAbstract newState)
    {
        stateMachine.ChangeState(newState);
    }

    public virtual void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;

        Vector3 horizontalVelocity = direction * movementSpeed;

        rb.linearVelocity = new Vector3(
            horizontalVelocity.x,
            rb.linearVelocity.y,
            horizontalVelocity.z
        );
    }

    public void MoveAwayFrom(Vector3 target)
    {
        Vector3 direction = (transform.position - target).normalized;
        rb.linearVelocity = direction * movementSpeed;
    }

    public void StopMoving()
    {
        rb.linearVelocity = Vector3.zero;
    }

    protected virtual void FixedUpdate()
    {
        
    }
}
