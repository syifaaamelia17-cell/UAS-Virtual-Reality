using UnityEngine;
using UnityEngine.InputSystem;

public class AutoRotate : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float delay = 3f;

    private float idleTimer;

    private void Update()
    {
        if (Mouse.current.leftButton.isPressed || Mouse.current.delta.ReadValue().sqrMagnitude > 0.01f)
        {
            idleTimer = 0f;
            return;
        }

        idleTimer += Time.deltaTime;

        if (idleTimer >= delay)
            transform.Rotate(Vector3.up, speed * Time.deltaTime);
    }

    public void ResetIdle()
    {
        idleTimer = 0f;
    }
}
