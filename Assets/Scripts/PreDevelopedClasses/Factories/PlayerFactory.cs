using UnityEngine;

public class PlayerFactory : IFactory<Player>
{
    public Transform spawnTransform;
    public Player playerPrefab;
    public float speed = 5;
    public override Player CreateObject()
    {
        Player player = Player.Instantiate(playerPrefab, spawnTransform);
        player.speed = 5;
        player.Activate();
        CameraManager.Instance.SetTarget(player.transform);
        return player;
    }
}
