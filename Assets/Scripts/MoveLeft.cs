using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;

    public bool isGameOver = false;
    private PlayerController playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerController.isGameOver)
        {
            speed = 0;
            return;
        }
        transform.Translate(speed * Time.deltaTime * Vector3.left);
    }
}
