using UnityEngine;

public class PlayerFactory : IFactory<Player>
{
    public Transform spawnTransform;
    public Player playerPrefab;
    public override Player CreateObject()
    {
        Player player = Player.Instantiate(playerPrefab, spawnTransform);
        CameraManager.Instance.SetTarget(player.transform);
        return player;
    }
}
