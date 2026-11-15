using UnityEngine;

// Chase camera with a fixed horizontal field of view, so both lanes stay in frame
// on any aspect ratio (tall 19.5:9 phones included). Shake respects Reduce Motion.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 6.2f, -7.5f);
    public float pitch = 30f;
    public float horizontalFov = 46f;
    public float followX = 0.45f;

    Camera cam;
    float shakeTime, shakeAmount;
    float lastAspect;

    void Awake()
    {
        cam = GetComponent<Camera>();
        transform.rotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    public void Shake(float amount, float duration)
    {
        if (GameSettings.ReduceMotion) return;
        shakeAmount = amount;
        shakeTime = duration;
    }

    void LateUpdate()
    {
        if (cam && !Mathf.Approximately(cam.aspect, lastAspect))
        {
            lastAspect = cam.aspect;
            cam.fieldOfView = Mathf.Clamp(Camera.HorizontalToVerticalFieldOfView(horizontalFov, cam.aspect), 40f, 85f);
        }
        if (!target) return;
        var p = new Vector3(target.position.x * followX, 0f, target.position.z) + offset;
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            p += (Vector3)(Random.insideUnitCircle * shakeAmount);
        }
        transform.position = p;
    }
}
