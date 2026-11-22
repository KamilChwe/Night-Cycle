using System;
using UnityEngine;

public class Bike : MonoBehaviour, IInteractable
{
    Highlight highlight = new Highlight();

    public string InteractMessage => interactMessage;

    [SerializeField] string interactMessage;

    [SerializeField] Camera bikeCamera;

    public CharacterController Controller
    { get; set; }

    public float Speed
    { get; set; }

    bool onBike = false;

    public void Interact()
    {
        Debug.Log("You got on the bike");
        if (!onBike)
        {
            bikeCamera.gameObject.SetActive(true);
            GameObject player = GameObject.Find("Player").gameObject;
            player.SetActive(false);
            transform.GetComponent<BikeMovement>().enabled = true;
            onBike = true;
        }
        else
        {
            bikeCamera.gameObject.SetActive(false);
            GameObject player = GameObject.Find("Player").gameObject;
            Transform exit = this.transform.Find("Exit");
            player.transform.position = new Vector3(exit.position.x, exit.position.y, exit.position.z);
            player.SetActive(true);
            transform.GetComponent<BikeMovement>().enabled = false;
            onBike = false;
        }
    }
}

