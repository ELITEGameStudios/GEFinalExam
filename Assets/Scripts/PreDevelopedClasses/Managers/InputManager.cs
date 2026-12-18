using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    [SerializeField] private KeyCode[] pauseKeys, action1Keys, quitKeys, startGameKeys;
    public delegate void ImpulseEventDelegate();
    public event ImpulseEventDelegate pause, startGame, shootAction, quit;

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
                DoShootAction();
                break;
            }
        }
        foreach (KeyCode key in quitKeys)
        {
            if( Input.GetKeyDown(key) ) 
            {
                DoQuitInput();
                break;
            }
        }
    }

    public void DoPauseInput()
    {
        try{
            pause.Invoke();
        }
        catch{Debug.Log("Nothing subscribed");}
    }
    public void DoStartGame()
    {
        try{
            startGame.Invoke();
        }
        catch{Debug.Log("Nothing subscribed");}
    }
    public void DoShootAction()
    {
        try{
            shootAction.Invoke();
        }
        catch{Debug.Log("Nothing subscribed");}
    }
    public void DoQuitInput()
    {
        try{
            quit.Invoke();
        }
        catch{Debug.Log("Nothing subscribed");}
    }

    public Vector2 MoveInput()
    {
        return new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        );
    }
}
