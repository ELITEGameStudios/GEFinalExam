using UnityEngine;

[System.Serializable]
public class DeadState : State
{
    [SerializeField] GameObject stateUI;

    public override void Begin(State previousState)
    {
        stateUI.SetActive(true);
    }

    public override void End()
    {
        stateUI.SetActive(false);
        active = false;
    }

    public override bool EndCondition()
    {
        throw new System.NotImplementedException();
    }

    public override void Periodic()
    {
        throw new System.NotImplementedException();
    }
}
