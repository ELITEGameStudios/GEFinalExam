using UnityEngine;

[System.Serializable]
public class MainMenuState : State
{
    [SerializeField] GameObject stateUI;

    public MainMenuState() : base()
    {
        
    }

    public override void Begin(State previousState)
    {
        stateUI.SetActive(true);
    }

    public override void End()
    {
        stateUI.SetActive(false);
    }

    public override void Periodic()
    {
        
    }

    public override bool EndCondition()
    {
        return false;
    }
}
