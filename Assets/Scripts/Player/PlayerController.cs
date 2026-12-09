using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] Transform cameraRoot;
    [SerializeField] float moveSpeed = 3.2f, gravity = -18f, lookSensitivity = 2f;
    private CharacterController controller;
    private float pitch, verticalVelocity;
    private Vector2 moveInput, lookInput;
    private void Awake() => controller = GetComponent<CharacterController>();
    private void Update()
    {
        Vector2 move = moveInput, look = lookInput;
#if UNITY_EDITOR || UNITY_STANDALONE
        move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.touchCount == 0) look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif
        transform.Rotate(Vector3.up, look.x * lookSensitivity);
        pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -80f, 80f);
        if (cameraRoot) cameraRoot.localRotation = Quaternion.Euler(pitch, 0, 0);
        Vector3 horizontal = Vector3.ClampMagnitude(transform.right * move.x + transform.forward * move.y, 1) * moveSpeed;
        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        controller.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);
    }
    public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1);
    public void SetLookInput(Vector2 value) => lookInput = value;
    public void ClearLookInput() => lookInput = Vector2.zero;
}