using System;
using UnityEngine;

/// Attach to the player car. Longer, faster, sideways drifts build a bigger multiplier.
/// Crashing mid-drift loses the unbanked points.
[RequireComponent(typeof(CarController))]
public class DriftScorer : MonoBehaviour
{
    public float bankDelay = 1f, comboGrowth = 0.5f, maxMultiplier = 10f;

    public float TotalScore { get; private set; }
    public float CurrentScore { get; private set; }
    public float Multiplier { get; private set; } = 1f;
    public bool Drifting { get; private set; }
    public bool Enabled = true;

    public event Action<float> OnBanked;
    public event Action<float> OnLost;

    CarController car; float endTimer, driftTime;

    void Awake() { car = GetComponent<CarController>(); }

    void Update()
    {
        if (!Enabled) return;
        if (car.IsDrifting)
        {
            Drifting = true; endTimer = 0f; driftTime += Time.deltaTime;
            Multiplier = Mathf.Min(maxMultiplier, 1f + driftTime * comboGrowth);
            CurrentScore += car.SpeedKmh * Mathf.Clamp01(car.DriftAngle / 60f) * Multiplier * Time.deltaTime;
        }
        else if (CurrentScore > 0f)
        {
            Drifting = false; endTimer += Time.deltaTime;
            if (endTimer >= bankDelay) Bank();
        }
    }

    void Bank()
    {
        TotalScore += CurrentScore; OnBanked?.Invoke(CurrentScore); Reset();
    }

    void OnCollisionEnter(Collision c)
    {
        if (CurrentScore > 0f && c.relativeVelocity.magnitude > 4f) { OnLost?.Invoke(CurrentScore); Reset(); }
    }

    void Reset() { CurrentScore = 0f; Multiplier = 1f; driftTime = 0f; endTimer = 0f; Drifting = false; }
}
