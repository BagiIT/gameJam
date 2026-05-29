using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 3f;
    public Sprite sprite;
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

        Vector2 currentPos = transform.position;
        Vector2 targetPos = path.points[index].position;

        transform.position = Vector2.MoveTowards(
            currentPos,
            targetPos,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(currentPos, targetPos) < 0.1f)
        {
            index++;

            if (index >= path.points.Count)
            {
                Destroy(gameObject);
            }
        }
    }
}
