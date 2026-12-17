using UnityEngine;

public class MovingState : AIAbstract
{
    protected DwellerController dweller;
    public MovingState(DwellerController controller) : base(controller)
    {
        dweller = controller;
    }
    
    public MovingState(AIController controller) : base(controller)
    {

    }
    public override string StateName
    {
        get { return "Moving State"; }
    }
    public override void Enter()
    {
        base.Enter();

        dweller.SetMoveSpeed(dweller.MovingSpeed);

        dweller.BatTarget = null;
    }

    public override void Update()
    {
        base.Update();

        if (dweller.Health <= 0)
        {
            dweller.ChangeState(dweller.DeadState);
            return;
        }

        if (dweller.ScareCount > 0 && dweller.BatIsInRange())
        {
            dweller.ScareCount--;
            dweller.ChangeState(dweller.FleeState);
            return;
        }

        if (!dweller.FlareExists || !dweller.FindFlare())
        {
            dweller.ChangeState(dweller.IdleState);
            return;
        }

        float distance = Vector3.Distance(dweller.transform.position,dweller.FlareTarget.position);

        if (distance <= dweller.FlareReachDistance)
        {
            Object.Destroy(dweller.FlareTarget.gameObject);
            dweller.FlareTarget = null;

            dweller.ChangeState(dweller.IdleState);
            return;
        }

        dweller.MoveTowards(dweller.FlareTarget.position);
    }

    public override void Exit()
    {
        base.Exit();

        dweller.StopMoving();
    }
}
