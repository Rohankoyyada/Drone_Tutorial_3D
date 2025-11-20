using UnityEngine;

public class Waypoint : MonoBehaviour
{
    public float triggerDistance = 3f;
    public Transform player;
    public Waypoint nextWaypoint;

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);

        if (dist < triggerDistance)
        {
            gameObject.SetActive(false);

            if (nextWaypoint != null)
                nextWaypoint.gameObject.SetActive(true);
        }
    }
}
