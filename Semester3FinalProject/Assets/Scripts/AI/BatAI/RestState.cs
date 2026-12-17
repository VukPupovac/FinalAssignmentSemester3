using UnityEngine;

public class RestState : AIAbstract
{
    protected BatController bat;
    public RestState(BatController controller) : base(controller)
    {
        bat = controller;
    }
    public RestState(AIController controller) : base(controller)
    {

    }
    public override string StateName
    {
        get { return "Rest State"; }
    }
    public override void Enter()
    {
        base.Enter();

        bat.StopMoving();

        bat.DwellerTarget = null;

        bat.SelectNextPatrolTarget();

        bat.RestTimer = bat.RestDuration;
    }

    public override void Update()
    {
        base.Update();

        if (bat.Health <= 0)
        {
            bat.ChangeState(bat.DiedState);
        }

        if (bat.IsDwellerInRange())
        {
            Debug.Log("CaveDwellerDetected");
            bat.ChangeState(bat.ChaseState);
            return;
        }

        bat.RestTimer -= Time.deltaTime;

        if (bat.RestTimer <= 0f)
        {
            bat.ChangeState(bat.PatrolState);
            return;
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
