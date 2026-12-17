using UnityEngine;

public class ChaseState : AIAbstract
{
    protected BatController bat;
    public ChaseState(BatController controller) : base(controller)
    {
        bat = controller;
    }
    public ChaseState(AIController controller) : base(controller)
    {

    }
    public override string StateName
    {
        get { return "Chase State"; }
    }
    public override void Enter()
    {
        base.Enter();

        bat.SetMoveSpeed(bat.ChaseSpeed);

        Debug.Log("Bat is chasing the Dweller");
    }

    public override void Update()
    {
        base.Update();

        if (bat.Health <= 0)
        {
            bat.ChangeState(bat.DiedState);
            return;
        }

        if (!bat.IsDwellerInRange())
        {
            bat.ChangeState(bat.PatrolState);
            return;
        }

        if (bat.DwellerTarget != null)
        {
            bat.MoveTowards(bat.DwellerTarget.position);
        }
    }

    public override void Exit()
    {
        base.Exit();

        bat.StopMoving();
        bat.DwellerTarget = null;
    }
}
