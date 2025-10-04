using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    public LayerMask canBeClickedOn;
    private NavMeshAgent myAgent;
    public Animator animator;
    public Vector3 speed;

    void Start()
    {
        myAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray cameraToCursor = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(cameraToCursor, out hitInfo, 100, canBeClickedOn))
            {
                myAgent.SetDestination(hitInfo.point);
            }
        }

        speed = myAgent.velocity;

        animator.SetFloat("Speed", Mathf.Abs(speed.x) + Mathf.Abs(speed.z));
    }
}
