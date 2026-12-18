using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    
    [SerializeField] public StateMachine gameStateMachine;
    [SerializeField] private MainMenuState mainMenu;
    [SerializeField] private GameState inGame;
    [SerializeField] private DeadState deathScreen;
    [SerializeField] private PausedState pauseScreen;
    public ObjectPool bulletPool;
    [SerializeField] private ObjectPool[] objectPools;

    public delegate void GameOverDelegate(bool win);
    public delegate void StartGameDelegate();
    public event GameOverDelegate OnGameOver;
    public event StartGameDelegate OnStartGame;
    

    void Start()
    {
        gameStateMachine = new StateMachine();
        gameStateMachine.Initialize(mainMenu);

        pauseScreen.SetTargetState(inGame);
        mainMenu.SetTargetState(inGame);

        bulletPool.InitializePool(25);
    }

    public void StartGame()
    {
        if(gameStateMachine.currentState != inGame && gameStateMachine.currentState != pauseScreen)
        gameStateMachine.TransitionState(inGame);
    }

    void Update()
    {
        gameStateMachine.Periodic();
    }

    public void CleanupGame()
    {
        foreach (ObjectPool pool in objectPools)
        {
            pool.ResetPool();
        }

        gameStateMachine.TransitionState(mainMenu);
    }

    public Player GetPlayer()
    {
        return inGame.player;
    }
    
}
