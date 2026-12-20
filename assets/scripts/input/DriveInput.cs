using UnityEngine;

/// Single source of truth for driving input (touch, keyboard, gamepad all write here).
public static class DriveInput
{
    public static float Steer;      // -1..1
    public static float Throttle;   // 0..1
    public static float Brake;      // 0..1 (also reverse when stopped)
    public static bool Handbrake;
    public static bool CameraPressed;

    public static void Reset() { Steer = Throttle = Brake = 0; Handbrake = false; CameraPressed = false; }
}
