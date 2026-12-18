using UnityEngine;

[System.Serializable]
public class PausedState : State
{
    [SerializeField] GameObject pauseUI;
    public override void Begin(State previousState)
    {
        Time.timeScale = 0;
        pauseUI.SetActive(true);

        InputManager.Instance.pause += OnUnpauseInput;
        InputManager.Instance.startGame += OnUnpauseInput;
    }

    public override void Periodic()
    {
        
    }

    void OnUnpauseInput() { End(); }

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
    }

}
