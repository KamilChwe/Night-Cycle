using UnityEngine;
public class Player : MonoBehaviour
{
    private void Awake()
    {
        playerObject = this.gameObject;
        Speed = 12f;
    }

    public GameObject playerObject
    {  get; set; }

    public float Speed
    { get; set; }

    public bool IsGrounded
    { get; set; }

    public GameObject LookingAt
    { get; set; }

    public bool OnBike
    { get; set; }
}
