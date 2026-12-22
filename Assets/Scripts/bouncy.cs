using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bouncy : MonoBehaviour
{
    void OnCollisionEnter(Collision collidedWithThis)
    {
    //rigidPlayer.velocity.y =  speed;
    Vector3 localVelocity = transform.InverseTransformDirection(rigidPlayer.velocity);
    localVelocity.y = speed;
    rigidPlayer.velocity = transform.TransformDirection(localVelocity);
    }

    public float speed = 5f;
    public Rigidbody rigidPlayer;
}
