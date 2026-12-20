using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Data")] public CarStats stats;

    [Header("Wheels (order: FL, FR, RL, RR)")]
    public WheelCollider[] colliders = new WheelCollider[4];
    public Transform[] meshes = new Transform[4];

    [Header("Lights")]
    public GameObject[] brakeLights;
    public GameObject[] headlights;
    public GameObject[] reverseLights;

    [Header("Misc")]
    public Transform centerOfMass;
    public ParticleSystem[] tireSmoke;   // one per wheel, optional
    public TrailRenderer[] skidMarks;    // one per wheel, optional

    public float SpeedKmh { get; private set; }
    public float Health { get; private set; } = 100f;
    public bool IsDrifting { get; private set; }
    public float DriftAngle { get; private set; }

    Rigidbody rb;
    WheelFrictionCurve[] baseSide = new WheelFrictionCurve[4];
    bool reversing;

    // Input source: the player reads DriveInput; AI cars set useExternalInput and fill in* fields.
    [Header("Input / Race")]
    public bool useExternalInput;
    public bool locked;   // true during race countdown
    [HideInInspector] public float inSteer, inThrottle, inBrake;
    [HideInInspector] public bool inHandbrake;
    public static float GripMultiplier = 1f;   // rain lowers this
    float SteerIn => locked ? 0f : (useExternalInput ? inSteer : DriveInput.Steer);
    float Thr => locked ? 0f : (useExternalInput ? inThrottle : DriveInput.Throttle);
    float Brk => locked ? 0f : (useExternalInput ? inBrake : DriveInput.Brake);
    bool Hand => locked || (useExternalInput ? inHandbrake : DriveInput.Handbrake);

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (stats != null) ApplyStats();
        if (centerOfMass) rb.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
        else rb.centerOfMass += Vector3.down * 0.4f;
        for (int i = 0; i < 4; i++) baseSide[i] = colliders[i].sidewaysFriction;
    }

    public void ApplyStats()
    {
        rb.mass = stats.mass;
        foreach (var w in colliders)
        {
            var s = w.suspensionSpring; s.spring = stats.spring; s.damper = stats.damper; s.targetPosition = 0.5f;
            w.suspensionSpring = s; w.suspensionDistance = stats.suspensionDistance;
            var f = w.forwardFriction; f.stiffness = stats.grip; w.forwardFriction = f;
            var sf = w.sidewaysFriction; sf.stiffness = stats.grip; w.sidewaysFriction = sf;
        }
    }

    void FixedUpdate()
    {
        float fwdSpeed = Vector3.Dot(rb.velocity, transform.forward);
        SpeedKmh = rb.velocity.magnitude * 3.6f;

        float throttle = Thr, brake = Brk;
        // Brake input becomes reverse when (almost) stopped and throttle is not pressed.
        reversing = brake > 0.1f && throttle < 0.1f && fwdSpeed < 1f;
        float drive = reversing ? -brake * 0.6f : throttle;
        float brakeForce = (!reversing && brake > 0.1f) ? brake * stats.brakeTorque : 0f;
        if (Hand) brakeForce = stats.brakeTorque * 2f;

        // Soft top speed limiter
        if (SpeedKmh > stats.topSpeedKmh && fwdSpeed > 0) drive = 0;

        // Speed-sensitive steering
        float steerLimit = Mathf.Lerp(stats.maxSteerAngle, stats.maxSteerAngle * 0.35f, Mathf.Clamp01(SpeedKmh / 180f));
        float targetSteer = SteerIn * steerLimit;
        for (int i = 0; i < 2; i++)
            colliders[i].steerAngle = Mathf.Lerp(colliders[i].steerAngle, targetSteer, Time.fixedDeltaTime * 8f);

        for (int i = 0; i < 4; i++)
        {
            bool driven = stats.allWheelDrive || (stats.rearWheelDrive ? i >= 2 : i < 2);
            int count = stats.allWheelDrive ? 4 : 2;
            colliders[i].motorTorque = driven ? drive * stats.motorTorque / (count / 2f) : 0f;
            bool rear = i >= 2;
            colliders[i].brakeTorque = Hand ? (rear ? brakeForce : 0f) : brakeForce * (rear ? 0.4f : 0.6f);
        }

        ApplyDriftFriction();
        rb.AddForce(-transform.up * stats.downforce * SpeedKmh);  // grows with speed
        UpdateDriftState();
        UpdateVisuals();
    }

    void ApplyDriftFriction()
    {
        for (int i = 0; i < 4; i++)
        {
            var f = baseSide[i];
            float k = stats.grip * GripMultiplier;
            if (i >= 2 && Hand && !locked) k *= stats.driftGrip;
            f.stiffness = k;
            colliders[i].sidewaysFriction = f;
        }
    }

    void UpdateDriftState()
    {
        Vector3 v = rb.velocity; v.y = 0;
        DriftAngle = v.magnitude > 3f ? Vector3.Angle(transform.forward, v) : 0f;
        IsDrifting = SpeedKmh > 25f && DriftAngle > 15f && DriftAngle < 120f;
    }

    void UpdateVisuals()
    {
        for (int i = 0; i < 4; i++)
        {
            colliders[i].GetWorldPose(out Vector3 p, out Quaternion q);
            if (meshes[i]) { meshes[i].position = p; meshes[i].rotation = q; }

            bool skid = colliders[i].GetGroundHit(out WheelHit hit) &&
                        (Mathf.Abs(hit.sidewaysSlip) > 0.45f || Mathf.Abs(hit.forwardSlip) > 0.6f);
            if (skidMarks != null && i < skidMarks.Length && skidMarks[i]) skidMarks[i].emitting = skid;
            if (tireSmoke != null && i < tireSmoke.Length && tireSmoke[i])
            {
                var em = tireSmoke[i].emission; em.enabled = skid;
            }
        }
        bool braking = Brk > 0.1f && !reversing || Hand;
        Toggle(brakeLights, braking); Toggle(reverseLights, reversing);
    }

    static void Toggle(GameObject[] arr, bool on) { if (arr != null) foreach (var g in arr) if (g) g.SetActive(on); }
    public void SetHeadlights(bool on) => Toggle(headlights, on);

    void OnCollisionEnter(Collision c)
    {
        float impact = c.relativeVelocity.magnitude;
        if (impact < 4f) return;
        Health = Mathf.Max(0f, Health - impact * 0.8f);
        DeformMesh(c);
    }

    // Lightweight crash deformation: dents vertices near the contact point.
    // Requires the body MeshFilter's mesh to be Read/Write enabled in import settings.
    public MeshFilter bodyMesh;
    public float dentRadius = 0.6f, dentStrength = 0.15f;
    void DeformMesh(Collision c)
    {
        if (!bodyMesh || !bodyMesh.mesh.isReadable) return;
        Mesh m = bodyMesh.mesh; Vector3[] v = m.vertices;
        Vector3 pt = bodyMesh.transform.InverseTransformPoint(c.GetContact(0).point);
        float k = Mathf.Clamp01(c.relativeVelocity.magnitude / 30f) * dentStrength;
        for (int i = 0; i < v.Length; i++)
        {
            float d = (v[i] - pt).magnitude;
            if (d < dentRadius) v[i] += (pt - v[i]).normalized * k * (1f - d / dentRadius)
                                         + Random.insideUnitSphere * 0.01f;
        }
        m.vertices = v; m.RecalculateNormals(); m.RecalculateBounds();
    }

    public void Repair() { Health = 100f; }
}
