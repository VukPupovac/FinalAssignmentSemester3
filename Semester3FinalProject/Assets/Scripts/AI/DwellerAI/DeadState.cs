using UnityEngine;

public class DeadState : AIAbstract
{
    protected DwellerController dweller;
    public DeadState(DwellerController controller) : base(controller)
    {
        dweller = controller;
    }

    public DeadState(AIController controller) : base(controller)
    {

    }
    public override string StateName
    {
        get { return "Dead State"; }
    }
    public override void Enter()
    {
        base.Enter();

        dweller.StopMoving();

        Object.Destroy(dweller.gameObject);
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }
}
