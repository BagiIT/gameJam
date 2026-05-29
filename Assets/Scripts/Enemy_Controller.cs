using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 3f;

    private Path path;
    private int index = 0;

    public void Init(Path assignedPath)
    {
        path = assignedPath;
        index = 0;
    }

    void Update()
    {
        if (path == null || path.points.Count == 0)
            return;

        Transform target = path.points[index];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            index++;

            if (index >= path.points.Count)
            {
                Destroy(gameObject);
            }
        }
    }
}
