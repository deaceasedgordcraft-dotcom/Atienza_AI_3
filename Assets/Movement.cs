using System.Collections.Generic;
using UnityEngine;

public class AIMovement : MonoBehaviour
{
    public Pathfinding pathfinder;
    public float speed = 5f;

    List<Node> path;
    int targetIndex;

    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Vector2 target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            path = pathfinder.FindPath(transform.position,target);

            if(path != null)
                targetIndex = 0;
        }

        FollowPath();
    }

    void FollowPath()
    {
        if(path == null || targetIndex >= path.Count)
            return;

        Vector2 targetPos = path[targetIndex].worldPosition;

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );

        if(Vector2.Distance(transform.position,targetPos) < 0.1f)
            targetIndex++;
    }
}