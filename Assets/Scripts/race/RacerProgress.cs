using System;
using UnityEngine;

/// Tracks lap/checkpoint progress for the player and every AI car.
[RequireComponent(typeof(CarController))]
public class RacerProgress : MonoBehaviour
{
    public string racerName = "Racer";
    public float reachRadius = 14f;

    public WaypointPath Path { get; private set; }
    public CarController Car { get; private set; }
    public int Lap { get; private set; }
    public int NextIndex { get; private set; } = 1;
    public int TotalLaps { get; private set; }
    public bool Finished { get; private set; }
    public float FinishTime { get; private set; }
    public bool Running;
    public Action<RacerProgress> OnFinished;

    float raceStart;

    void Awake() { Car = GetComponent<CarController>(); }

    public void Init(WaypointPath path, int laps)
    {
        Path = path; TotalLaps = laps; Lap = 0; NextIndex = 1; Finished = false;
    }

    public void BeginRace() { Running = true; raceStart = Time.time; }

    public Vector3 TargetPoint => Path.Get(NextIndex);
    public Vector3 PointAfterTarget => Path.Get(NextIndex + 1);

    /// Higher = further ahead. Continuous across waypoints and laps.
    public float Progress
    {
        get
        {
            if (Path == null) return 0f;
            int idx = NextIndex == 0 ? Path.Count : NextIndex;
            Vector3 prev = Path.Get(NextIndex - 1), next = Path.Get(NextIndex);
            float seg = Mathf.Max(1f, Vector3.Distance(prev, next));
            float d = Mathf.Clamp01(Vector3.Distance(transform.position, next) / seg);
            return Lap * Path.Count + idx - d;
        }
    }

    void Update()
    {
        if (!Running || Finished || Path == null) return;
        if (Vector3.Distance(transform.position, TargetPoint) > reachRadius) return;

        int reached = NextIndex;
        NextIndex = (NextIndex + 1) % Path.Count;
        if (reached == 0)                 // crossed the start/finish line after a full circuit
        {
            Lap++;
            NextIndex = 1;
            if (Lap >= TotalLaps)
            {
                Finished = true; FinishTime = Time.time - raceStart;
                OnFinished?.Invoke(this);
            }
        }
    }
}
