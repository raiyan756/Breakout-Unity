using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class DhakaMovement : MonoBehaviour
{
    public InputActionAsset controls;
    public Transform view;
    public float walkSpeed = 3.5f;
    public float runSpeed = 5.5f;

    public bool IsPaused { get; private set; }
    public Vector2 TouchMove { get; set; }
    public bool TouchRun { get; set; }
    public System.Action InputCancelled;
    public event System.Action InteractRequested;
    public event System.Action PhoneRequested;
    public System.Func<bool> MovementGate;
    public bool IsRunning { get; private set; }
    public bool ControlsLocked { get; private set; }

    private CharacterController controller;
    private InputActionAsset instance;
    private InputAction move;
    private InputAction run;
    private InputAction pause;
    private InputAction interact;
    private InputAction phone;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        instance = Instantiate(controls);
        move = instance.FindAction("Gameplay/Move", true);
        move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow").With("Down","<Keyboard>/downArrow").With("Left","<Keyboard>/leftArrow").With("Right","<Keyboard>/rightArrow");
        run = instance.FindAction("Gameplay/Run", true);
        pause = instance.FindAction("Gameplay/Pause", true);
        interact = instance.FindAction("Gameplay/Interact", true);
        phone = instance.FindAction("Gameplay/Phone", true);
    }

    private void OnEnable() => instance.Enable();

    private void Update()
    {
        if (pause.WasPressedThisFrame() && !ControlsLocked)
            SetPaused(!IsPaused);
        if (IsPaused || ControlsLocked)
            return;
        if (phone.WasPressedThisFrame())
            PhoneRequested?.Invoke();
        if (interact.WasPressedThisFrame())
            InteractRequested?.Invoke();
        if (ControlsLocked || IsPaused || (MovementGate != null && !MovementGate()))
            return;

        Vector2 keyboardMove = move.ReadValue<Vector2>();
        Vector2 direction = Vector2.ClampMagnitude(keyboardMove + TouchMove, 1);
        Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(view.right, Vector3.up).normalized;
        Vector3 horizontal = forward * direction.y + right * direction.x;

        if (controller.isGrounded && verticalSpeed < 0)
            verticalSpeed = -2;
        verticalSpeed += Physics.gravity.y * Time.deltaTime;
        IsRunning = run.IsPressed() || TouchRun;
        float speed = IsRunning ? runSpeed : walkSpeed;
        controller.Move((horizontal * speed + Vector3.up * verticalSpeed) * Time.deltaTime);

        if (horizontal.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                Quaternion.LookRotation(horizontal), 540 * Time.deltaTime);
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused || ControlsLocked;
        CancelTouchInput();
    }

    public void CancelTouchInput()
    {
        TouchMove = Vector2.zero;
        TouchRun = false;
        IsRunning = false;
        InputCancelled?.Invoke();
    }

    public void UnlockControls()
    {
        ControlsLocked = false;
        verticalSpeed = 0;
        SetPaused(false);
    }

    public void LockControls()
    {
        ControlsLocked = true;
        SetPaused(true);
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            SetPaused(true);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SetPaused(true);
    }

    private void OnDisable()
    {
        instance.Disable();
        SetPaused(true);
    }

    private void OnDestroy()
    {
        if (instance != null)
            Destroy(instance);
    }
}

