using UnityEngine;

public abstract class AIAbstract
{
    protected AIController controller;

    public abstract string StateName { get; }

    public AIAbstract(AIController controller)
    {
        this.controller = controller;
    }
    
    public virtual void Enter()
    {
        Debug.Log($"AI Entered {StateName}");
    }
    
    public virtual void Update()
    {
        
    }

    public virtual void Exit()
    {
        Debug.Log($"AI Exited {StateName}");
    }
}
