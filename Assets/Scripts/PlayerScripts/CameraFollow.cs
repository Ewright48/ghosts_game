using UnityEngine;

public class CameraFollowClamped : MonoBehaviour
{
    public Transform target;
    public BoxCollider2D roomBounds;
    public float smoothSpeed = 5f;
    public Vector3 offset;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;

        if (roomBounds != null)
        {
            Vector2 min = roomBounds.bounds.min;
            Vector2 max = roomBounds.bounds.max;

            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            float clampX = Mathf.Clamp(desired.x, min.x + halfWidth, max.x - halfWidth);
            float clampY = Mathf.Clamp(desired.y, min.y + halfHeight, max.y - halfHeight);

            desired = new Vector3(clampX, clampY, transform.position.z);
        }

        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }
}