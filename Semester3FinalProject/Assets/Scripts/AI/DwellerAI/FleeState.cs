using UnityEngine;

public class FleeState : AIAbstract
{
    protected DwellerController dweller;
    public FleeState(DwellerController controller) : base(controller)
    {
        dweller = controller;
    }
    
    public FleeState(AIController controller) : base(controller)
    {

    }

    public override string StateName
    {
        get { return "Flee State"; }
    }

    private Vector3 fleeDirection;


    public override void Enter()
    {
        base.Enter();

        dweller.IsFleeing = true;

        fleeDirection = dweller.GetFleeDirection();

        dweller.SetMoveSpeed(dweller.FleeSpeed);
        
        dweller.FleeTimer = dweller.FleeDuration;

        dweller.CalmClick = false;
    }

    public override void Update()
    {
        base.Update();

        if (dweller.Health <= 0)
        {
            dweller.ChangeState(dweller.DeadState);
            return;
        }

        dweller.MoveTowards(dweller.transform.position + fleeDirection);

        dweller.FleeTimer -= Time.deltaTime;

        if (dweller.FleeTimer <= 0f || dweller.CalmClick)
        {
            if (dweller.FindFlare())
            {
                dweller.ChangeState(dweller.MovingState);
            }
            else
            {
                dweller.ChangeState(dweller.IdleState);
            }
            return;
        }
    }

    public override void Exit()
    {
        base.Exit();

        dweller.StopMoving();
        dweller.BatTarget = null;
        dweller.IsFleeing = false;
    }
}
