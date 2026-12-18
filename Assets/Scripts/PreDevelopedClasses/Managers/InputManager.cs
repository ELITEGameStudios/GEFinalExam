using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    [SerializeField] private KeyCode[] pauseKeys, action1Keys, action2Keys, startGameKeys;
    public delegate void ImpulseEventDelegate();
    public event ImpulseEventDelegate pause, startGame, action1, action2;

    void Update()
    {
        foreach (KeyCode key in pauseKeys)
        {
            if( Input.GetKeyDown(key) ) 
            {
                DoPauseInput();
                break;
            }
        }
        foreach (KeyCode key in startGameKeys)
        {
            if( Input.GetKeyDown(key) ) 
            {
                DoStartGame();
                break;
            }
        }
        foreach (KeyCode key in action1Keys)
        {
            if( Input.GetKeyDown(key) ) 
            {
                DoAction1Input();
                break;
            }
        }
        foreach (KeyCode key in action2Keys)
        {
            if( Input.GetKeyDown(key) ) 
            {
                DoAction2Input();
                break;
            }
        }
    }

    public void DoPauseInput()
    {
        pause.Invoke();
    }
    public void DoStartGame()
    {
        startGame.Invoke();
    }
    public void DoAction1Input()
    {
        action1.Invoke();
    }
    public void DoAction2Input()
    {
        action2.Invoke();
    }

    public Vector2 MoveInput()
    {
        return new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        );
    }
}
