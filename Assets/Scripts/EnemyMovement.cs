
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 3f;

    private EnemyPath path;
    private int currentPoint = 0;

    public void Initialize(EnemyPath enemyPath)
    {
        path = enemyPath;
        currentPoint = 0;
    }

    void Update()
    {
        if (path == null || path.points.Length == 0)
            return;

        Transform target = path.points[currentPoint];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Rotate toward walking direction
        Vector3 direction = target.position - transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        // Check if enemy reached waypoint
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            currentPoint++;

            // Reached the end
            if (currentPoint >= path.points.Length)
            {
                Destroy(gameObject);
            }
        }
    }
}
