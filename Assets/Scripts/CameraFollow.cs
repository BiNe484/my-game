using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    private Rigidbody playerRb;

    [Header("Normal Follow")]
    public Vector3 offset = new Vector3(0, 2, -10);
    public float lookOffset = 3f;
    public float smoothTime = 0.2f;

    [Header("Speed Mode")]
    public float speedThreshold = 12f; // vượt tốc này thì bật chế độ đặc biệt

    [Header("Zoom")]
    public Camera cam;
    public float normalFOV = 60f;
    public float fastFOV = 85f;
    public float zoomSmooth = 2f;

    [Header("Rotation")]
    public float rotateSmooth = 5f;

    private Vector3 velocity;
    private float currentLookX = 0f;

    [Header("Ultimate")]
    public bool isUltimate = false;
    public float ultimateDistance = 4f;
    public float ultimateFOV = 40f;
    public float ultimateSpeed = 5f;

    void Start()
    {
        playerRb = player.GetComponent<Rigidbody>();

        if (cam == null)
            cam = Camera.main;
    }

    void LateUpdate()
    {
        if (isUltimate)
        {
            Vector3 targetPos = player.position + new Vector3(0, 1.5f, -ultimateDistance);

            transform.position = Vector3.Lerp(
                transform.position,
                targetPos,
                Time.unscaledDeltaTime * ultimateSpeed
            );

            Quaternion rot = Quaternion.LookRotation(player.position - transform.position);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rot,
                Time.unscaledDeltaTime * ultimateSpeed
            );

            cam.fieldOfView = Mathf.Lerp(
                cam.fieldOfView,
                ultimateFOV,
                Time.unscaledDeltaTime * ultimateSpeed
            );

            return;
        }
        float inputX = Input.GetAxisRaw("Horizontal");
        float speed = playerRb.linearVelocity.magnitude;

        // ===== CHECK FAST MODE =====
        bool isFast = speed > speedThreshold;

        // ===== LOOK OFFSET =====
        float targetLookX = inputX * lookOffset;
        currentLookX = Mathf.Lerp(currentLookX, targetLookX, Time.deltaTime * 5f);

        Vector3 targetPosition = player.position + offset + new Vector3(currentLookX, 0, 0);

        if (!isFast)
        {
            // ===== NORMAL MODE =====
            transform.position = Vector3.SmoothDamp(
                transform.position,
                targetPosition,
                ref velocity,
                smoothTime
            );

            // reset rotation nhẹ về mặc định
            Quaternion targetRot = Quaternion.LookRotation(player.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 2f);

            // zoom bình thường
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, normalFOV, Time.deltaTime * zoomSmooth);
        }
        else
        {
            // ===== FAST MODE 🔥 =====

            // ❌ không đuổi sát nữa → giảm giật
            transform.position = Vector3.SmoothDamp(
                transform.position,
                player.position + offset,
                ref velocity,
                smoothTime * 1.5f // chậm hơn chút khi fast
            );

            // ✅ xoay camera nhìn thẳng player
            Quaternion lookRot = Quaternion.LookRotation(player.position - transform.position);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRot,
                Time.deltaTime * rotateSmooth
            );

            // ✅ zoom out mạnh
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fastFOV, Time.deltaTime * zoomSmooth);
        }
    }
}