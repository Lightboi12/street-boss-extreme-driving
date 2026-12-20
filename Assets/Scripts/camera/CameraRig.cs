using UnityEngine;

public enum CamMode { Third, First, Cockpit, Front, Cinematic }

/// Create empty child transforms on the car for First/Cockpit/Front and assign them here.
public class CameraRig : MonoBehaviour
{
    public Transform target;
    public Transform firstAnchor, cockpitAnchor, frontAnchor;
    public CamMode mode = CamMode.Third;

    public Vector3 thirdOffset = new Vector3(0, 2.2f, -6f);
    public float follow = 6f, look = 8f;
    float cineAngle;

    void LateUpdate()
    {
        if (!target) return;
        if (DriveInput.CameraPressed) { DriveInput.CameraPressed = false; Cycle(); }

        switch (mode)
        {
            case CamMode.Third:
                Smooth(target.TransformPoint(thirdOffset), target.position + Vector3.up * 1.2f); break;
            case CamMode.First: Snap(firstAnchor); break;
            case CamMode.Cockpit: Snap(cockpitAnchor); break;
            case CamMode.Front: Snap(frontAnchor); break;
            case CamMode.Cinematic:
                cineAngle += Time.deltaTime * 15f;
                Vector3 p = target.position + Quaternion.Euler(0, cineAngle, 0) * new Vector3(0, 2.5f, -8f);
                Smooth(p, target.position + Vector3.up); break;
        }
    }

    void Smooth(Vector3 pos, Vector3 lookAt)
    {
        transform.position = Vector3.Lerp(transform.position, pos, Time.deltaTime * follow);
        var rot = Quaternion.LookRotation(lookAt - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * look);
    }

    void Snap(Transform a)
    {
        if (!a) { mode = CamMode.Third; return; }
        transform.SetPositionAndRotation(a.position, a.rotation);
    }

    public void Cycle() { mode = (CamMode)(((int)mode + 1) % 5); }
}
