using UnityEngine;

public enum CarCategory { Supercar, Sports, Muscle, Luxury, SUV, OffRoad, Hypercar }

[CreateAssetMenu(menuName = "StreetBoss/Car Stats")]
public class CarStats : ScriptableObject
{
    public string carId = "car_01";
    public string displayName = "Street Runner";
    public CarCategory category = CarCategory.Sports;
    public int price = 0;

    [Header("Physics")]
    public float mass = 1400f;
    public float motorTorque = 1800f;     // per driven wheel
    public float brakeTorque = 3500f;
    public float maxSteerAngle = 32f;
    public float topSpeedKmh = 220f;
    public float downforce = 40f;
    [Range(0.4f, 2f)] public float grip = 1.2f;
    [Range(0.2f, 1f)] public float driftGrip = 0.55f; // rear sideways grip while handbrake is held
    public bool rearWheelDrive = true;
    public bool allWheelDrive = false;

    [Header("Suspension")]
    public float spring = 35000f;
    public float damper = 4500f;
    public float suspensionDistance = 0.25f;
}
