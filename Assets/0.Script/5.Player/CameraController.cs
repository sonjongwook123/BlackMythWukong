using Player;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("카메라 설정")]
    public float cameraDistance = 5.0f;
    public float cameraHeight = 2.0f;

    [Header("마우스 회전 설정")]
    public float mouseSensitivity = 100.0f;
    public Vector2 pitchMinMax = new Vector2(-40, 85);

    private float _yaw = 0.0f;
    private float _pitch = 0.0f;

    public PlayerFSM _fsm;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (_fsm == null) return;

        _yaw += _fsm.GetMouseInput().x * mouseSensitivity * Time.deltaTime;
        _pitch -= _fsm.GetMouseInput().y * mouseSensitivity * Time.deltaTime;

        _pitch = Mathf.Clamp(_pitch, pitchMinMax.x, pitchMinMax.y);

        Vector3 playerRotation = new Vector3(0, _yaw, 0);
        Quaternion cameraRotation = Quaternion.Euler(_pitch, _yaw, 0);

        Vector3 desiredPosition = _fsm.transform.position - cameraRotation * Vector3.forward * cameraDistance;
        desiredPosition.y += cameraHeight;

        transform.position = desiredPosition;
        transform.rotation = cameraRotation;
    }
}