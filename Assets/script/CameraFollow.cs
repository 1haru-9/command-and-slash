
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("カメラ位置")]
    public Vector3 offset = new Vector3(8f, 9f, -8f);

    [Header("追従速度")]
    public float followSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );

        transform.LookAt(target.position);
    }
}
