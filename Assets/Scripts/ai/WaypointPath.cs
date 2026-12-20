using System.Collections.Generic;
using UnityEngine;

/// Parent object: every child transform is a waypoint, in order. Child 0 is the start/finish line.
public class WaypointPath : MonoBehaviour
{
    public float gizmoRadius = 2f;
    public List<Transform> Points { get; private set; } = new List<Transform>();
    public int Count => Points.Count;

    void Awake() { Rebuild(); }
    public void Rebuild() { Points.Clear(); foreach (Transform c in transform) Points.Add(c); }
    public Vector3 Get(int i) => Points[((i % Count) + Count) % Count].position;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        int n = transform.childCount;
        for (int i = 0; i < n; i++)
        {
            Vector3 a = transform.GetChild(i).position, b = transform.GetChild((i + 1) % n).position;
            Gizmos.DrawSphere(a, gizmoRadius); Gizmos.DrawLine(a, b);
        }
    }
}
