using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotateFunny : MonoBehaviour
{
    [SerializeField] private float maxYaw = 30f;
    [SerializeField] private float smoothSpeed = 5f;

    private Quaternion startRotation;

    private void Start()
    {
        startRotation = transform.rotation;
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        float x = (mousePos.x / Screen.width) * 2f - 1f;
        x = Mathf.Clamp(x, -1f, 1f);

        Quaternion target = startRotation * Quaternion.Euler(0f, x * maxYaw, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, smoothSpeed * Time.deltaTime);
    }
}