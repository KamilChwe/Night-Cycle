using UnityEngine;

// TODO - CONVERT TO PHYSICS/VELOCITY BASED MOVEMENT
public class BikeMovement : MonoBehaviour
{
    // Create a bike object
    Bike bike;

    [SerializeField] AudioClip pedaling;
    [SerializeField] AudioClip coasting;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize the bike object
        bike = GetComponent<Bike>();

        // Set the bike speed and controller in the bike object
        bike.Speed = 18f;
        bike.controller = gameObject.GetComponent<CharacterController>();
    }
    // TODO IMPLEMENT NEW INPUT SYSTEM
    void FixedUpdate()
    {
        MoveBike();

        AudioController.instance.deleteAudio();
    }

    // Lets the player move the bike
    void MoveBike()
    {
        // Get the input from both Axis and the to corresponding variables
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Create a V3 which equals transform forward times'd by z
        Vector3 move = transform.forward * z;

        // If x is greater than 0, move the bike right
        // TODO - ADD BIKE LEAN ON Z AXIS
        if (x > 0)
        {
            bike.controller.transform.Rotate(Vector3.up * Time.deltaTime * 30f);
            LeanBike(x);
        }
        // Else If x is less than 0, move the bike left
        else if (x < 0)
        {
            bike.controller.transform.Rotate(Vector3.up * Time.deltaTime * -30f);
            LeanBike(x);
        }


        // Move the controller by the vector, move speed, and deltatime
        bike.controller.Move(move * bike.Speed * Time.deltaTime);
        if (GameObject.Find("SFXObject(Clone)") != null)
        {
            return;
        }
        TeleportPlayer();
        ResetBikeLean();
        AudioController.instance.playAudioLoop(coasting, gameObject.transform, 0.5f);
    }

    void TeleportPlayer()
    {
        GameObject player = GameObject.Find("Player");
        player.transform.position = bike.seat.transform.position;
    }

    // Lean the bike left or right when moving
    void LeanBike(float direction)
    {
        GameObject camera = GameObject.Find("Main Camera");
        // Max Lean indicates the maximum tilt of bike on z axis
        float maxLean = 15f;
        // Lean speed is how fast we get to that tilt
        float leanSpeed = 3f;

        // Target Z, direction is either 1 or -1, this lets us set the max lean to corresponding left or right
        float targetZ = -direction * maxLean;
        
        // Create the target rotation using Euler angles
        Quaternion target = Quaternion.Euler(0, transform.eulerAngles.y, targetZ);
        // Smoothly rotate from current to target lean
        transform.rotation = Quaternion.Slerp(transform.rotation, target, leanSpeed * Time.deltaTime);
    }

    // Reset the rotation of the bike when not moving left or right
    void ResetBikeLean()
    {
        float leanSpeed = 4f;

        Quaternion target = Quaternion.Euler(0, transform.eulerAngles.y, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, leanSpeed * Time.deltaTime);
    }
}
