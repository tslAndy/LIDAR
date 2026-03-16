using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Transform cameraTrs;
    public float moveSpeed;
    public float sensitivity;

    public CharacterController controller;

    private Vector2 velocity;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        controller.Move((transform.right * velocity.x + transform.forward * velocity.y) * Time.deltaTime);
    }

    private void OnMove(InputValue val)
    {
        velocity = val.Get<Vector2>().normalized * moveSpeed;
    }

    private void OnLook(InputValue val)
    {
        Vector2 delta = sensitivity * Time.deltaTime * val.Get<Vector2>();
        Vector3 rot = transform.rotation.eulerAngles;
        rot.y += delta.x;
        transform.rotation = Quaternion.Euler(rot);

        rot = cameraTrs.rotation.eulerAngles;
        rot.x -= delta.y;
        cameraTrs.rotation = Quaternion.Euler(rot);
    }
}
