# GEFinalExam

NOAH SIMMONS

Singleton: Used in CameraManager, GameManager, InputManager
Factory: Used for Bullets creation, Player creation, an Effects Creation script exists but isnt implemented
Observer: 
    Implemented in InputManager on different input calls like pausing or shooting, and button clicks
    GameManager, contains events related to the starting and ending of games

State: 
    Implemented a variant of FSM in the GameManager to track main menu, game status, pause status, and death events
    Implemented a state machine in Bullets to extend their functionality to many future behaviours. Seen in Bullet, BulletState, and BasicBulletState

Plugin:
    Implemented FMOD and looped an audio I made for Game Sound.

References: I only took an audio file I made from another project in game sound, as well as taking a look at the Singleton implementation lecture slides to help debug/grasp a better way of implementing it.