using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public Animator movement;
    void Update()

    {

        float blend = 0f;

        float speed = 30;

        float rotationSpeed = 80;



        float horizontal = Input.GetAxis("Horizontal");

        float vertical = Input.GetAxis("Vertical");

        float mouseRotate = Input.GetAxis("Mouse X");



        transform.Translate(Vector3.forward * Time.deltaTime * speed * vertical);

        transform.Rotate(Vector3.up * Time.deltaTime * rotationSpeed * horizontal);

        transform.Rotate(Vector3.up * Time.deltaTime * rotationSpeed * mouseRotate);



        if (vertical > 0)

        {

            blend = Mathf.Clamp(vertical, 0, 1);

        }

        else if (vertical < 0)

        {

            blend = 0;

        }

        movement.SetFloat("Blend", blend);
    }
}
