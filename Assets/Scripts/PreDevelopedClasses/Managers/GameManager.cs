using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    
    [SerializeField] private StateMachine gameStateMachine;
    [SerializeField] private MainMenuState mainMenu;
    [SerializeField] private GameState inGame;
    [SerializeField] private State deathScreen;
    [SerializeField] private PausedState pauseScreen;

    public delegate void GameOverDelegate(bool win);
    public delegate void StartGameDelegate();
    public event GameOverDelegate OnGameOver;
    public event StartGameDelegate OnStartGame;
    

    void Start()
    {
        gameStateMachine.Initialize(mainMenu);
    }

    void Update()
    {
        gameStateMachine.Periodic();
    }

    public Player GetPlayer()
    {
        return inGame.player;
    }
    
}
