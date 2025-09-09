using UnityEngine;

public class StateMachine
{
    public EntityState CurrentState { get; private set; }
    public bool canChangeState;

    public void Initialize(EntityState initialState)
    {
        canChangeState = true;
        CurrentState = initialState;
        CurrentState.Enter();
    }

    public void ChangeState(EntityState newState)
    {
        if (CurrentState != null)
        {
            CurrentState.Exit();
        }
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void UpdateActivaState()
    {
        CurrentState.Update();
    }

    public void SwitchOffStateMachine() => canChangeState = false;
}
