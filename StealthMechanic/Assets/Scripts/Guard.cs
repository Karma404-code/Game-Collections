using UnityEngine;
using System.Collections;
using UnityEngine.Rendering.Universal;

public class Guard : MonoBehaviour
{
    public Transform path;
    public float moveSpeed;
    public float turnSpeed;

    public Light2D spotLight;
    public float viewDistance;
    public Color originalColor;
    public LayerMask obstacleLayer;

    public float maxDiscoverTime = 0.5f;
    float discoverTime;

    float viewAngle;
    Transform player;

    void Start()
    {
        player = FindAnyObjectByType<Player>().transform;
        viewAngle = spotLight.pointLightOuterAngle;
        transform.position = path.GetChild(0).position;
        StartCoroutine(MoveTowardNextWaypoint());
        spotLight.color = Color.green;
        discoverTime = maxDiscoverTime;
    }

    void Update()
    {
        if (discoverTime <= 0) print("Game Over");
        if (CanSeePlayer())
        {
            spotLight.color = Color.red;
            discoverTime -= Time.deltaTime;
        }
         else
        {
            spotLight.color = Color.green;
            discoverTime = maxDiscoverTime;
        }
    }


    IEnumerator MoveTowardNextWaypoint()
    {
        int i = 0;
        while (true)
        {
            yield return StartCoroutine(TurnToFace(path.GetChild(i).position));
            yield return StartCoroutine(Move(path.GetChild(i).position));

            i = (i + 1) % path.childCount;
        }
    }

    IEnumerator Move(Vector3 nextPosition)
    {
        while (Vector3.Distance(transform.position, nextPosition) > 0.01f )
        {
            transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = nextPosition;
    }

    IEnumerator TurnToFace(Vector3 nextPosition)
    {
        Vector3 dirToLook = (nextPosition - transform.position).normalized;
        float turnAngle = Mathf.Atan2(dirToLook.y, dirToLook.x) * Mathf.Rad2Deg;

        while (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, turnAngle)) > 0.05f)
        {
            float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, turnAngle, turnSpeed * Time.deltaTime);
            transform.eulerAngles = new Vector3(0, 0, angle);
            yield return null;
        }

        transform.eulerAngles = new Vector3(0, 0, turnAngle);
    }

    bool CanSeePlayer()
    {
        if (Vector3.Distance(transform.position, player.position) < viewDistance)
        {
            Vector3 dirToPlayer = (player.position - spotLight.transform.position).normalized;
            float angle = Vector3.Angle(transform.right, dirToPlayer);
            if (angle < viewAngle / 2f)
            {
                if (!Physics2D.Linecast(transform.position, player.position, obstacleLayer))
                {
                    return true;
                }
            }
        }
        return false;
    }

    void OnDrawGizmos()
    {
        Transform startPoint = path.GetChild(0);
        Transform prevPoint = startPoint;
        foreach(Transform waypoint in path)
        {
            Gizmos.DrawSphere(waypoint.position, 0.3f);
            Gizmos.DrawLine(prevPoint.position, waypoint.position);
            prevPoint = waypoint;
        }
        Gizmos.DrawLine(prevPoint.position, startPoint.position);

        Gizmos.color= Color.white;
        Gizmos.DrawRay(transform.position, transform.right * viewDistance);
    }
}
