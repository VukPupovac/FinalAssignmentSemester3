using UnityEngine;

public class DiedState : AIAbstract
{
    protected BatController bat;
    public DiedState(BatController controller) : base(controller)
    {
        bat = controller;
    }
    public DiedState(AIController controller) : base(controller)
    {

    }
    public override string StateName
    {
        get { return "Died State"; }
    }
    public override void Enter()
    {
        base.Enter();

        bat.StopMoving();

        Object.Destroy(bat.gameObject);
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
