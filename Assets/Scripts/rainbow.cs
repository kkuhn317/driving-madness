using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rainbow : MonoBehaviour
{
    public float timebetweencolors = 1.0f;
    
    void Start () 
    {
        InvokeRepeating("changecolor", 0.1f, timebetweencolors);
    }
    
    
    private void changecolor() 
    {
        // pick a random color
        Color newColor = new Color( Random.value, Random.value, Random.value, 1.0f );
        // apply it on current object's material
        gameObject.GetComponent<Renderer>().material.color = newColor;

    }

}
