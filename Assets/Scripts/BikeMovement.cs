using Assets.Scripts;
using UnityEngine;

public class BikeMovement : MonoBehaviour
{
    // Create a bike object
    Bike bike;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bike = gameObject.AddComponent<Bike>();
        bike.Speed = 18f;
        bike.Controller = gameObject.GetComponent<CharacterController>();
    }

    void FixedUpdate()
    {
        // Get the input from both Axis and the to corresponding variables
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Create a V3 which equals transform forward times'd by z
        Vector3 move = transform.forward * z;

        if (x > 0)
        {
            bike.Controller.transform.Rotate(Vector3.up * Time.deltaTime * 30f);
        }
        else if (x < 0)
        {
            bike.Controller.transform.Rotate(Vector3.up * Time.deltaTime * -30f);
        }


        // Move the controller by the vector, move speed, and deltatime
        bike.Controller.Move(move * bike.Speed * Time.deltaTime);
    }
}
