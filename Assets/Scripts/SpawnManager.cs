using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject obstaclePrefab;
    public PlayerController player;

    void Start()
    {
        InvokeRepeating("Spawn", 0, 2.0f);
    }

    void Spawn()
    {
        //if (player.isGameOver == false)
        if (!player.isGameOver)
        {
            Instantiate(
                obstaclePrefab,
                spawnPoint.position,
                obstaclePrefab.transform.rotation
            );
        }
    }
}
