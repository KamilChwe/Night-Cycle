using Assets.Scripts;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] AudioClip dFootStep;
    // Create a player object
    Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<Player>();
        player.playerObject = gameObject;
        // Set the speed of the character
        player.Speed = 12f;
    }

    // Update is called once per frame
    void Update()
    {
        // Get the input from both Axis and the to corresponding variables
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Create a V3 which equals transform right times'd by x and same with forward by z
        Vector3 move = transform.right * x + transform.forward * z;

        // Move the controller by the vector, move speed, and deltatime
        player.playerObject.GetComponent<CharacterController>().Move(move * player.Speed * Time.deltaTime);



        if (x != 0 || z != 0)
        {
            if (GameObject.Find("SFXObject(Clone)") != null)
            {
                return;
            }
            AudioController.instance.playAudio(dFootStep, gameObject.transform, 0.3f);
        }

    }
}
