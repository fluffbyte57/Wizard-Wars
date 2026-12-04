using Unity.Mathematics;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] 
    private float speed = 5f;

    [SerializeField]
    private float mouseSens = 0.1f;

    private Vector3 moveDirection;
    private float yRot;
    // Update is called once per frame

    void Update()
    {
        HandleMovement();
        ///handleRotation();
    }
    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

        transform.Translate(moveDirection * speed * Time.deltaTime);
    }
    private void handleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X");
        yRot += mouseX * mouseSens;

        transform.rotation = quaternion.Euler(0f, yRot, 0f);
    }
}
