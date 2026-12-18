using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StateMachine
{
    public State currentState, defaultState;
    bool initialized;

    public void Initialize(State defaultState)
    {
        this.defaultState = defaultState;
        TransitionState(defaultState);
    }

    public void Periodic()
    {
        if(!initialized) return;
        currentState.Periodic();
        if (currentState.EndCondition())
        {
            TransitionState(currentState.targetState);
        }
    }

    public void TransitionState(State newState)
    {

        currentState?.End();
        State previousState = currentState;
        newState ??= defaultState;
        
        currentState = newState;
        currentState.InternalBegin(previousState);
    }
}
