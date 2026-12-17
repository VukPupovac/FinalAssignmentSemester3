using UnityEngine;

public class IdleState : AIAbstract
{
    protected DwellerController dweller;
    public IdleState(DwellerController controller) : base(controller)
    {
        dweller = controller;
    }
    
    public IdleState(AIController controller) : base(controller)
    {

    }
    public override string StateName
    {
        get { return "Idle State"; }
    }


    public override void Enter()
    {
        base.Enter();

        dweller.StopMoving();
        dweller.FlareTarget = null;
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

        if (dweller.FindFlare())
        {
            dweller.ChangeState(dweller.MovingState);
            return;
        }
    }

    public override void Exit()
    {
        base.Exit();
        
        dweller.ScareCount = 1;
    }
}
