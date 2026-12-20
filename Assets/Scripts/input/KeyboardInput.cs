using UnityEngine;

/// Editor/desktop testing. Safe to leave in builds; it only runs where a keyboard exists.
public class KeyboardInput : MonoBehaviour
{
    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        DriveInput.Steer = Input.GetAxisRaw("Horizontal");
        DriveInput.Throttle = Mathf.Clamp01(Input.GetAxisRaw("Vertical"));
        DriveInput.Brake = Mathf.Clamp01(-Input.GetAxisRaw("Vertical"));
        DriveInput.Handbrake = Input.GetKey(KeyCode.Space);
        if (Input.GetKeyDown(KeyCode.C)) DriveInput.CameraPressed = true;
#endif
    }
}
