using UnityEngine;
using System.Collections;

public class Life : PickUps
{
    private Rigidbody rb;
    public int livesToAdd = 1;
    public override void OnPickup(GameObject player) => player.GetComponent<PlayerController>().lives += livesToAdd;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = new Vector2(0f, 2f);
    }
    
}
