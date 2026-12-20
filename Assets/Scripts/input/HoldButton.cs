using UnityEngine;
using UnityEngine.EventSystems;

public enum DriveAction { SteerLeft, SteerRight, Accelerate, Brake, Handbrake, Camera }

/// Put on a UI Button/Image. Holds an action while the finger is down.
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public DriveAction action;
    void Set(bool down)
    {
        switch (action)
        {
            case DriveAction.SteerLeft:  DriveInput.Steer = down ? -1f : 0f; break;
            case DriveAction.SteerRight: DriveInput.Steer = down ? 1f : 0f; break;
            case DriveAction.Accelerate: DriveInput.Throttle = down ? 1f : 0f; break;
            case DriveAction.Brake:      DriveInput.Brake = down ? 1f : 0f; break;
            case DriveAction.Handbrake:  DriveInput.Handbrake = down; break;
            case DriveAction.Camera:     if (down) DriveInput.CameraPressed = true; break;
        }
    }
    public void OnPointerDown(PointerEventData e) => Set(true);
    public void OnPointerUp(PointerEventData e) => Set(false);
    void OnDisable() => Set(false);
}
