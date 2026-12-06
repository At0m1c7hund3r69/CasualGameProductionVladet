using UnityEngine;
using UnityEngine.InputSystem;

public class PivotCamera : MonoBehaviour
{
    [Header("References")]
    public Camera mainCamera;

    [Header("Settings")]
    public float rotationSpeed = 0.2f;
    public float zoomSpeed = 0.05f;
    public float pcScrollZoomSpeed = 0.02f;
    public float minFOV = 25f;
    public float maxFOV = 70f;
    public float minOrthoSize = 2f;
    public float maxOrthoSize = 12f;

    public float pinchDeadzone = 2.5f;

    private bool wasTwoFingersTouching = false;
    private Vector2 prevPos0;
    private Vector2 prevPos1;

    private void Update()
    {
        if (mainCamera == null) return;

        HandleMouseInput();

        var touch = Touchscreen.current;
        if (touch == null) return;

        bool touch0Active = touch.touches[0].press.isPressed;
        bool touch1Active = touch.touches[1].press.isPressed;

        if (touch0Active && touch1Active)
        {
            HandleTwoFingerInput(touch);
        }
        else
        {
            wasTwoFingersTouching = false;
        }
    }

    private void HandleMouseInput()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        float scrollY = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(scrollY) > 0.01f)
        {
            ApplyZoom(scrollY * pcScrollZoomSpeed);
        }

        if (mouse.rightButton.isPressed)
        {
            float mouseDeltaX = mouse.delta.ReadValue().x;
            transform.Rotate(Vector3.up, mouseDeltaX * rotationSpeed, Space.World);
        }
    }

    private void HandleTwoFingerInput(Touchscreen touch)
    {
        Vector2 pos0 = touch.touches[0].position.ReadValue();
        Vector2 pos1 = touch.touches[1].position.ReadValue();

        if (!wasTwoFingersTouching)
        {
            wasTwoFingersTouching = true;
            prevPos0 = pos0;
            prevPos1 = pos1;
            return;
        }

        Vector2 delta0 = pos0 - prevPos0;
        Vector2 delta1 = pos1 - prevPos1;

        float prevDistance = Vector2.Distance(prevPos0, prevPos1);
        float currentDistance = Vector2.Distance(pos0, pos1);

        prevPos0 = pos0;
        prevPos1 = pos1;

        float averageDeltaX = (delta0.x + delta1.x) * 0.5f;
        float zoomDelta = currentDistance - prevDistance;

        if (Mathf.Abs(averageDeltaX) > Mathf.Abs(zoomDelta) || Mathf.Abs(zoomDelta) < pinchDeadzone)
        {
            transform.Rotate(Vector3.up, averageDeltaX * rotationSpeed, Space.World);
        }
        else
        {
            ApplyZoom(zoomDelta * zoomSpeed);
        }
    }

    private void ApplyZoom(float zoomAmount)
    {
        if (mainCamera.orthographic)
        {
            mainCamera.orthographicSize -= zoomAmount;
            mainCamera.orthographicSize = Mathf.Clamp(mainCamera.orthographicSize, minOrthoSize, maxOrthoSize);
        }
        else
        {
            mainCamera.fieldOfView -= zoomAmount;
            mainCamera.fieldOfView = Mathf.Clamp(mainCamera.fieldOfView, minFOV, maxFOV);
        }
    }
}