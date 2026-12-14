using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputActionAsset playerActions;
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float turnSpeed = 10f;

    CharacterController controller;
    InputAction moveAction;
    Transform cam;
    Vector3 currentVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        moveAction = playerActions.FindAction("Move");
        cam = Camera.main.transform;
    }

    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 moveDir = cam.TransformDirection(new Vector3(input.x, 0, input.y));
        moveDir.y = 0;
        moveDir.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(moveDir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        currentVelocity = Vector3.Lerp(currentVelocity, moveDir * moveSpeed, 10f * Time.deltaTime);
        controller.SimpleMove(currentVelocity);
    }

    void OnEnable() => playerActions.FindActionMap("Player").Enable();
    void OnDisable() => playerActions.FindActionMap("Player").Disable();
}
