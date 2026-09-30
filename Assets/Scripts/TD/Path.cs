using UnityEngine;

public class Path : MonoBehaviour
{
    // Array of waypoints that define the path
    [SerializeField] private Transform[] waypoints;
    public int count => waypoints.Length;

    // Returns the position of the waypoints
    public Vector3 GetPosition(int index)
    {
        return waypoints[index].position;
    }

    // Draws the waypoints and lines between them in the Unity Editor only to help with visualization
    private void OnDrawGizmos()
    {
        if (waypoints == null)
            return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;

            Gizmos.DrawSphere(waypoints[i].position, 0.15f);

            if (i + 1 < waypoints.Length && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }
    }

}
