using UnityEngine;
using UnityEngine.AI;

public class FollowPlayer : MonoBehaviour
{

    public GameObject Player;
    public Vector3 Offset;
    private Vector3 Speed;
    public SpriteRenderer spriteRenderer;
    private NavMeshAgent playerAgent;


    void Start()
    {
        playerAgent = Player.GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Follow the player's position
        transform.position = Player.transform.position + Offset;

        // Get player's current velocity
        Speed = playerAgent.velocity;
        Debug.Log(Speed);

        // Flip sprite based on movement direction (x axis)
        if (Speed.x > 0.01f) // moving right
        {
            spriteRenderer.flipX = false;
        }
        else if (Speed.x < -0.01f) // moving left
        {
            spriteRenderer.flipX = true;
        }
    }
}
