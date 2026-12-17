using UnityEngine;

public class PatrolState : AIAbstract
{
    protected BatController bat;
    public PatrolState(BatController controller) : base(controller)
    {
        bat = controller;
    }
    public PatrolState(AIController controller) : base(controller)
    {

    }
    public override string StateName
    {
        get { return "Patrol State"; }
    }
    public override void Enter()
    {
        base.Enter();

        bat.StopMoving();

        bat.SetMoveSpeed(bat.PatrolSpeed);

        Debug.Log(bat.PatrolSpeed);

        if (bat.CurrentPatrolTarget == null)
        {
            Debug.LogWarning("No patrol target assigned");
        }
        else
        {
            Debug.Log("Patrol target: " + bat.CurrentPatrolTarget.name);
        }
    }

    public override void Update()
    {
        base.Update();

        if (bat.Health <= 0)
        {
            bat.ChangeState(bat.DiedState);
            return;
        }

        if (bat.IsDwellerInRange())
        {
            bat.ChangeState(bat.ChaseState);
        }

        Transform target = bat.CurrentPatrolTarget;

        bat.MoveTowards(target.position);

        float distance = Vector3.Distance(bat.transform.position, target.position);

        if (distance <= bat.TargetReachDistance)
        {
            bat.StopMoving();
            bat.transform.position = target.position;
            bat.ChangeState(bat.RestState);
            return;
        }
    }

    public override void Exit()
    {
        base.Exit();
        bat.StopMoving();
    }
}
