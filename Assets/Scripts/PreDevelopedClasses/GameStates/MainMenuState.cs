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
        InputManager.Instance.startGame += OnDoStartGame;
    }

    public override void End()
    {
        stateUI.SetActive(false);
        InputManager.Instance.startGame -= OnDoStartGame;
    }

    void OnDoStartGame()
    {
        GameManager.Instance.StartGame();
    }

    public override void Periodic()
    {
        
    }

    public override bool EndCondition()
    {
        return false;
    }
}
