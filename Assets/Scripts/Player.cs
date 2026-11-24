using UnityEngine;
public class Player : MonoBehaviour
{
    public GameObject playerObject
    {  get; set; }

    public float Speed
    { get; set; }

    public GameObject LookingAt
    { get; set; }

    public bool onBike
    { get; set; }
}
