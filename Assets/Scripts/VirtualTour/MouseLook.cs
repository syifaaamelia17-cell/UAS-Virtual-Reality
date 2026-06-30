using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private float sensitivity = 2f;
    [SerializeField] private float smoothing = 10f;
    [SerializeField] private bool invertY = false;
    [SerializeField] private AutoAdvance autoAdvance;

    private Vector2 smoothVelocity;
    private Vector2 currentRotation;
    private Vector2 lastMousePosition;
    private bool isDragging;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
    }

    private void Update()
    {
        if (!Mouse.current.leftButton.isPressed)
        {
            isDragging = false;
            return;
        }

        if (HotspotManager.IsPointerOverHotspot)
            return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        if (!isDragging)
        {
            lastMousePosition = mousePos;
            isDragging = true;
            if (autoAdvance != null) autoAdvance.ResetTimer();
            return;
        }

        Vector2 delta = mousePos - lastMousePosition;
        lastMousePosition = mousePos;

        if (invertY) delta.y = -delta.y;

        smoothVelocity = Vector2.Lerp(smoothVelocity, delta, smoothing * Time.deltaTime);
        currentRotation += smoothVelocity * sensitivity * 0.01f;

        currentRotation.y = Mathf.Clamp(currentRotation.y, -90f, 90f);

        transform.localRotation = Quaternion.Euler(-currentRotation.y, currentRotation.x, 0f);
    }
}
