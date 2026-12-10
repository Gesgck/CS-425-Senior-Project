using UnityEngine;
using UnityEngine.SceneManagement;

public class enemyScript : MonoBehaviour
{
    private enum State
    {
        Idle,
        Chasing,
        Searching,
        Returning
    }

    [SerializeField] private Transform player;
    [SerializeField] private float viewDistance = 7f;
    [Range(1f, 360f)]
    [SerializeField] private float fieldOfViewAngle = 90f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask playerMask;
    [SerializeField] private string uniqueEnemyID;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("0: Down, 1: Up, 2: Right, 3: Left")]
    [SerializeField] private Sprite[] directionalSprites = new Sprite[4];

    private State currentState = State.Idle;
    private Vector2 homePosition;
    private Vector2 homeDir = Vector2.down;
    [SerializeField] private Vector2 currentDir = Vector2.right;
    private Vector2 lastSeenPosition;

    private void Start()
    {
        // If this enemy was already defeated previously, delete it on spawn
        if (GameManager.Instance != null && GameManager.Instance.IsEnemyDefeated(uniqueEnemyID))
        {
            Destroy(gameObject);
        }
    }

    private void Awake()
    {
        homePosition = transform.position;
        transform.rotation = Quaternion.identity;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        homeDir = currentDir.sqrMagnitude > 0.0001f
            ? currentDir.normalized
            : Vector2.down;

        currentDir = homeDir;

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
        if (MapPause.IsPaused || player == null)
            return;
            
        if (player == null)
            return;

        if (CanSeePlayer())
        {
            lastSeenPosition = player.position;
            currentState = State.Chasing;
        }

        switch (currentState)
        {
            case State.Idle:
                break;
            case State.Chasing:
                MoveToward(lastSeenPosition);
                UpdateVisionConeAim();
                if (!CanSeePlayer() && Vector2.Distance(transform.position, lastSeenPosition) <= 0.05f)
                {
                    currentState = State.Searching;
                }
                break;

            case State.Searching:
                //To be implemented later

                currentState = State.Returning;
                lastSeenPosition = homePosition;
                UpdateVisionConeAim();
                break;

            case State.Returning:
                if (Vector2.Distance(transform.position, homePosition) <= 0.05f)
                {
                    transform.position = homePosition;
                    currentDir = homeDir;
                    currentState = State.Idle;
                    UpdateFacingSprite(currentDir);
                }

                MoveToward(lastSeenPosition);
                break;
        }
    }
    private void UpdateVisionConeAim()
    {
        Vector2 currentPos = transform.position;
        Vector2 desiredDir;

        // Snap toward the player
        desiredDir = lastSeenPosition - currentPos;
      
        if (desiredDir.sqrMagnitude > 0.0001f)
        {
            currentDir = desiredDir.normalized;
            UpdateFacingSprite(currentDir);
        }
    }

    private bool CanSeePlayer()
    {
        Vector2 currentPos = transform.position;
        Vector2 toPlayer = (Vector2)player.position - currentPos;
        float distanceToPlayer = toPlayer.magnitude;

        if (distanceToPlayer > viewDistance || distanceToPlayer <= 0.0001f)
        {
            return false;
        }

        Vector2 forward = currentDir.sqrMagnitude > 0.0001f ? currentDir.normalized : Vector2.down;
        Vector2 dirToPlayer = toPlayer / distanceToPlayer;
        float angleBetween = Vector2.Angle(forward, dirToPlayer);

        if (angleBetween > fieldOfViewAngle * 0.5f)
        {
            return false;
        }

        // Raycast toward player. If an obstacle is hit first, sight is blocked
        RaycastHit2D hit = Physics2D.Raycast(currentPos, dirToPlayer, distanceToPlayer, obstacleMask | playerMask);
        if (hit.collider == null)
        {
            return false;
        }

        return ((1 << hit.collider.gameObject.layer) & playerMask) != 0;
    }

    private void MoveToward(Vector2 destination)
    {
        Vector2 currentPos = transform.position;
        Vector2 delta = destination - currentPos;

        if (delta.sqrMagnitude > 0.0001f)
        {
            Vector2 desiredDir = delta.normalized;
            Vector2 smoothedDir = Vector2.Lerp(currentDir, desiredDir, turnSpeed * Time.deltaTime).normalized;
        }

        transform.position = Vector2.MoveTowards(currentPos, destination, moveSpeed * Time.deltaTime);
    }

    private void UpdateFacingSprite(Vector2 lookDir)
    {
        
        if (lookDir.sqrMagnitude <= 0.0001f || spriteRenderer == null || directionalSprites == null || directionalSprites.Length < 4)
        {
            return;
        }
       
        Vector2 dir = lookDir.normalized;
        int spriteIndex;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            spriteIndex = dir.x > 0f ? 2 : 3; // 2: Right, 3: Left
        }
        else
        {
            spriteIndex = dir.y > 0f ? 1 : 0; // 1: Up, 0: Down
        }
        
        if (directionalSprites[spriteIndex] != null)
        {
            spriteRenderer.sprite = directionalSprites[spriteIndex];
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                // Save player's current position
                GameManager.Instance.lastPosition = collision.transform.position;

                // Mark enemy as defeated
                GameManager.Instance.DefeatEnemy(uniqueEnemyID);
            }

            // Trigger the scene transition
            GameManager.Instance.ChangeScene("CardScene");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 origin = Application.isPlaying ? homePosition : (Vector2)transform.position;
        Vector2 activeFacing = Application.isPlaying && currentDir.sqrMagnitude > 0.0001f
            ? currentDir
            : (Vector2)transform.up;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(origin, 0.2f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Vector3 leftBoundary = Quaternion.Euler(0f, 0f, fieldOfViewAngle * 0.5f) * activeFacing;
        Vector3 rightBoundary = Quaternion.Euler(0f, 0f, -fieldOfViewAngle * 0.5f) * activeFacing;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, leftBoundary * viewDistance);
        Gizmos.DrawRay(transform.position, rightBoundary * viewDistance);

        if (Application.isPlaying && (currentState == State.Chasing || currentState == State.Searching))
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawSphere(lastSeenPosition, 0.2f);
        }
    }
}
