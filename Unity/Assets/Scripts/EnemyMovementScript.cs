using UnityEngine;

public class EnemyMovementScript : MonoBehaviour
{
    private enum State
    {
        Waiting,
        MovingToLastSeen,
    }

    [Header("Target & Vision")]
    [SerializeField] private Transform player;
    [SerializeField] private float viewDistance = 7f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask playerMask;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float arriveThreshold = 0.05f;

    private State currentState = State.Waiting;
    private Vector2 lastSeenPosition;

    private void Awake()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        // Keep updating lastSeenPosition whenever the player is visible
        Debug.Log($"CanSeePlayer about to check. Player={(player != null ? player.name : "NULL")}, State={currentState}");
        if (CanSeePlayer())
        {
            lastSeenPosition = player.position;
            currentState = State.MovingToLastSeen;
        }

        if (currentState == State.MovingToLastSeen)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                lastSeenPosition,
                moveSpeed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, lastSeenPosition) <= arriveThreshold)
            {
                transform.position = lastSeenPosition;
                currentState = State.Waiting;
            }
        }
    }

    private bool CanSeePlayer()
    {
        Debug.Log($"CanSeePlayer running. Player={(player != null ? player.name : "NULL")}, State={currentState}");
        Vector2 origin = transform.position;
        Vector2 toPlayer = (Vector2)player.position - origin;
        float distance = toPlayer.magnitude;

        if (distance > viewDistance || distance <= 0.0001f)
        {
            return false;
        }

        Vector2 direction = toPlayer / distance;
        RaycastHit2D hit = Physics2D.Raycast(origin, direction, distance, obstacleMask | playerMask);
        Debug.DrawLine(origin, hit.collider != null ? hit.point : origin + direction * distance, hit.collider != null ? Color.green : Color.red);

        if (hit.collider == null)
        {
            return false;
        }

        bool seesPlayer = ((1 << hit.collider.gameObject.layer) & playerMask) != 0;
        if (!seesPlayer)
        {
            Debug.Log($"Raycast hit '{hit.collider.name}' on layer '{LayerMask.LayerToName(hit.collider.gameObject.layer)}' instead of PlayerMask.");
        }

        return seesPlayer;
    }

}
