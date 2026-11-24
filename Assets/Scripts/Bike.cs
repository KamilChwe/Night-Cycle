using Assets.Scripts;
using System;
using UnityEngine;

public class Bike : MonoBehaviour, IInteractable
{
    public string InteractMessage => interactMessage;

    [SerializeField] string interactMessage;

    [SerializeField] public GameObject seat;

    public CharacterController controller
    { get; set; }

    public float Speed
    { get; set; }

    public void Interact(GameObject player)
    {
        if (!player.GetComponent<Player>().onBike)
        {
            GetOnBike(player);
        }
        else
        {
            GetOffBike(player);
        }
    }

    void GetOnBike(GameObject player)
    {
        Debug.Log("You got on the bike");
        player.GetComponent<CharacterController>().enabled = false;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.transform.position = seat.transform.position;
        gameObject.GetComponent<BikeMovement>().enabled = true;
        player.GetComponent<Player>().onBike = true;
    }

    void GetOffBike(GameObject player)
    {
        Debug.Log("You got off the bike");
        player.GetComponent<CharacterController>().enabled = true;
        player.GetComponent<PlayerMovement>().enabled = true;
        player.transform.position = new Vector3(seat.transform.position.x + 1.5f, 1, seat.transform.position.z);
        gameObject.GetComponent<BikeMovement>().enabled = false;
        player.GetComponent<Player>().onBike = false;
    }
}

