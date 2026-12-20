using UnityEngine;

[RequireComponent(typeof(CarController), typeof(RacerProgress))]
public class AIDriver : MonoBehaviour
{
    [Range(0.6f, 1.1f)] public float skill = 0.9f;       // 1.0 = drives near the car's limit
    public float cornerSlowdown = 70f;                   // angle (deg) at which speed drops to minimum
    public float minCornerSpeed = 55f;
    public float catchUpBoost = 0.08f;                   // gentle rubber-banding (max extra skill)

    CarController car; RacerProgress prog; float stuckTimer, reverseTimer;

    void Awake()
    {
        car = GetComponent<CarController>(); prog = GetComponent<RacerProgress>();
        car.useExternalInput = true;
    }

    void FixedUpdate()
    {
        car.inHandbrake = false; car.inThrottle = 0; car.inBrake = 0; car.inSteer = 0;
        if (car.locked || prog.Path == null) return;
        if (prog.Finished) { car.inBrake = 0.4f; return; }

        // Recovering from being stuck: reverse for a moment with opposite steering.
        if (reverseTimer > 0f)
        {
            reverseTimer -= Time.fixedDeltaTime;
            car.inBrake = 1f; car.inSteer = -Mathf.Sign(SteerToward(prog.TargetPoint)) * 0.8f;
            return;
        }

        float steer = SteerToward(prog.TargetPoint);
        Vector3 ln = transform.InverseTransformPoint(prog.PointAfterTarget);
        float cornerAngle = Mathf.Abs(Mathf.Atan2(ln.x, ln.z) * Mathf.Rad2Deg);

        float s = Mathf.Clamp(skill + CatchUp(), 0.6f, 1.15f);
        float targetSpeed = Mathf.Lerp(car.stats.topSpeedKmh * s, minCornerSpeed * s,
                                       Mathf.Clamp01(cornerAngle / cornerSlowdown));
        float speed = car.SpeedKmh;

        car.inSteer = steer;
        if (speed < targetSpeed - 4f) car.inThrottle = 1f;
        else if (speed > targetSpeed + 8f) car.inBrake = Mathf.Clamp01((speed - targetSpeed) / 40f);
        else car.inThrottle = 0.3f;

        // Stuck detection (wall, flipped, etc.)
        if (speed < 3f) stuckTimer += Time.fixedDeltaTime; else stuckTimer = 0f;
        if (stuckTimer > 2.5f) { reverseTimer = 1.5f; stuckTimer = 0f; }
    }

    float SteerToward(Vector3 worldPoint)
    {
        Vector3 local = transform.InverseTransformPoint(worldPoint);
        float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        return Mathf.Clamp(angle / car.stats.maxSteerAngle, -1f, 1f);
    }

    float CatchUp()
    {
        var rm = RaceManager.Instance; if (rm == null || rm.Player == null) return 0f;
        float gap = rm.Player.Progress - prog.Progress;   // positive = player ahead
        return Mathf.Clamp(gap / 6f, -1f, 1f) * catchUpBoost;
    }
}
