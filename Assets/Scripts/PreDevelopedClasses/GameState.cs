using UnityEngine;

public class GameState : State
{
    Player player;

    public override void Begin()
    {
        
    }

    public override void End()
    {
        
    }
    
    public override void Periodic()
    {
        
    }

    public override bool EndCondition()
    {
        return player.health <= 0;
    }

}
