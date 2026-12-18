using UnityEngine;

public class GameManager : Singleton
{
    
    [SerializeField] private StateMachine gameStateMachine;
    [SerializeField] private State mainMenu;
    [SerializeField] private State inGame;
    [SerializeField] private State deathScreen;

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
}
