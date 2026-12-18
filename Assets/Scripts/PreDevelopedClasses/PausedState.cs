using UnityEngine;

[System.Serializable]
public class PausedState : State
{
    [SerializeField] GameObject pauseUI;
    public override void Begin(State previousState)
    {
        Time.timeScale = 0;
        pauseUI.SetActive(true);
    }

    public override bool EndCondition()
    {
        return Input.GetKeyDown(KeyCode.Escape);
    }

    public override void Periodic()
    {
        
    }

    public override void End()
    {
        Time.timeScale = 1;
        pauseUI.SetActive(false);
    }
}
