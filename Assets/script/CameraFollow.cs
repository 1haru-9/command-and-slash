
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("カメラ位置")]
    public Vector3 offset = new Vector3(8f, 6f, -8f);

    [Header("追従速度")]
    public float followSpeed = 8f;

    private Quaternion fixedRotation;

    void Start()
    {
        // カメラの角度を固定
        fixedRotation = Quaternion.LookRotation(
            -offset.normalized,
            Vector3.up
        );

        transform.rotation = fixedRotation;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // プレイヤーの位置だけ追いかける
        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );

        // カメラの角度を固定
        transform.rotation = fixedRotation;
    }
}
