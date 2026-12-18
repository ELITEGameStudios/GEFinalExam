using UnityEngine;

public class PlayerFactory : MonoBehaviour, IFactory<Player>
{
    public Transform spawnTransform;
    public Player playerPrefab;
    public Player CreateObject()
    {
        Player player = Player.Instantiate(playerPrefab, spawnTransform);
        CameraManager.Instance.SetTarget(player.transform);
        return player;
    }
}
