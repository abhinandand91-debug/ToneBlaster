using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform gunPivot;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float aimSpeed = 90f;
    [SerializeField] private float minAngle = 10f;
    [SerializeField] private float maxAngle = 80f;

    private void Update()
    {
        HandleAim();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        float move = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            move = -1f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            move = 1f;
        }

        rb.velocity = new Vector2(move * moveSpeed, 0f);
    }

    private void HandleAim()
    {
        float input = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            input = 1f;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            input = -1f;
        }

        if (input == 0f)
        {
            return;
        }

        float z = gunPivot.localEulerAngles.z;

        if (z > 180f)
        {
            z -= 360f;
        }

        z += input * aimSpeed * Time.deltaTime;
        z = Mathf.Clamp(z, minAngle, maxAngle);

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, z);
    }
}