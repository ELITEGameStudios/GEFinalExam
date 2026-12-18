using UnityEngine;

public abstract class State
{
    public bool active;
    public State targetState;
    
    public State(State target = null)
    {
        this.targetState = target;
    }

    public State SetTargetState(State target) 
    { 
        targetState = target; 
        return this;
    }

    public void InternalBegin(){
        active = true;
        Begin();
    }

    public abstract void Begin(); 
    public abstract void Periodic(); 
    public abstract bool EndCondition(); 
    public abstract void End(); 
}
