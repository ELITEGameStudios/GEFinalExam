using UnityEngine;

[System.Serializable]
public class GameState : State
{
    public Player player;
    public PlayerFactory playerFactory;

    public override void Begin(State previousState)
    {
        if(previousState is not PausedState)
        {
            player = playerFactory.CreateObject(); 
        }
    }

    public override void Periodic()
    {
        
    }

    public override void End()
    {
        active = false;
    }

    public override bool EndCondition()
    {
        return !player.IsAlive();
    }

}
