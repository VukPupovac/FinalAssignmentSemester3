public class AIStateMachine
{
    public AIAbstract CurrentState { get; private set; }

    public void Initialize(AIAbstract startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(AIAbstract newState)
    {
        if (newState == null || CurrentState == newState)
            return;

        CurrentState?.Exit();

        CurrentState = newState;
        
        CurrentState.Enter();
    }

    public void Update()
    {
        CurrentState?.Update();
    }
}