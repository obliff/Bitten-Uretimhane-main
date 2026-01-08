using DG.Tweening;
using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform followObject;

    public float smoothTime;

    private Vector3 _velocity;

    public Camera mainCamera;

    private Vector3 _cameraStartPos;

    private void Start()
    {
        _cameraStartPos = mainCamera.transform.localPosition;
    }

    private void FixedUpdate()
    {
        var targetPos = followObject.transform.position;
        targetPos.y = 0;
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref _velocity, smoothTime);
    }

    public void ShakeCamera(float magnitude, float duration)
    {
        mainCamera.DOKill();
        mainCamera.transform.localPosition = _cameraStartPos;
        mainCamera.DOShakePosition(duration ,magnitude);
    }
}
