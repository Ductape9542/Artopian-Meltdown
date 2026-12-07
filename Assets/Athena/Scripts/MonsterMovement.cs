using UnityEngine;

public class MonsterMovement : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float moveSpeed;
    public int patrolDestination;

    private Vector3 initialScale;

    void Start()
    {
        // Saves whatever scale you set in the Inspector
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (patrolDestination == 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolPoints[0].position, moveSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, patrolPoints[0].position) < .2f)
            {
                // Keeps original size, faces positive X
                transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
                patrolDestination = 1;
            }
        }

        if (patrolDestination == 1)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolPoints[1].position, moveSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, patrolPoints[1].position) < .2f)
            {
                // Keeps original size, faces negative X
                transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
                patrolDestination = 0;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Change "PlatformerMovement" to match your player script's exact class name
            PlatformerMovement player = collision.gameObject.GetComponent<PlatformerMovement>();

            if (player != null)
            {
                player.KBCounter = player.KBTotalTime;

                if (collision.transform.position.x <= transform.position.x)
                {
                    player.KnockFromRight = true;
                }
                else
                {
                    player.KnockFromRight = false;
                }
            }
        }
    }
}
