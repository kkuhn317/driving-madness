using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class oneuptouch : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
{
    if(col.gameObject.name == carname)
    {
        col.gameObject.transform.localScale = new Vector3(carscale, carscale, carscale);

        if (golden == true) {
            col.gameObject.GetComponent<Rigidbody>().velocity = new Vector3(10, 10, 10);
        }

        sound.Play();
        Destroy(gameObject);
    }
}
    public string carname = "Car01";
    public AudioSource sound;
    public float carscale = 1;
    public bool golden = false;
}
