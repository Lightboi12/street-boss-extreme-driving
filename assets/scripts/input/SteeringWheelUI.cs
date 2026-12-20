using UnityEngine;
using UnityEngine.EventSystems;

/// On-screen steering wheel. Drag to rotate; releases back to center.
public class SteeringWheelUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform wheel;
    public float maxAngle = 120f;
    public float returnSpeed = 400f;
    bool held; float angle;

    public void OnPointerDown(PointerEventData e) { held = true; Apply(e); }
    public void OnDrag(PointerEventData e) => Apply(e);
    public void OnPointerUp(PointerEventData e) { held = false; }

    void Apply(PointerEventData e)
    {
        Vector2 c = RectTransformUtility.WorldToScreenPoint(e.pressEventCamera, wheel.position);
        Vector2 d = e.position - c;
        angle = Mathf.Clamp(-Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, -maxAngle, maxAngle);
    }

    void Update()
    {
        if (!held) angle = Mathf.MoveTowards(angle, 0f, returnSpeed * Time.unscaledDeltaTime);
        wheel.localEulerAngles = new Vector3(0, 0, angle);
        DriveInput.Steer = angle / maxAngle;
    }
}
