using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    private GameObject player;

    private void OnEnable()
    {
        player = GameObject.Find("Player");
        player.transform.position = transform.position;
    }
}
