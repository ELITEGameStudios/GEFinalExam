using UnityEngine;

[System.Serializable]
public class PausedState : State
{
    [SerializeField] GameObject pauseUI;
    public MainMenuState menuState;
    public override void Begin(State previousState)
    {
        Time.timeScale = 0;
        pauseUI.SetActive(true);

        InputManager.Instance.pause += OnUnpauseInput;
        InputManager.Instance.startGame += OnUnpauseInput;
        InputManager.Instance.quit += OnQuitInput;
    }

    public override void Periodic()
    {
        
    }

    void OnUnpauseInput() { GameManager.Instance.StartGame(); }
    void OnQuitInput() { GameManager.Instance.CleanupGame(); }

    public override bool EndCondition()
    {
        return false;
    }
    public override void End()
    {
        InputManager.Instance.pause += OnUnpauseInput;
        InputManager.Instance.startGame += OnUnpauseInput;

        Time.timeScale = 1;
        pauseUI.SetActive(false);
        active = false;
    }

}
