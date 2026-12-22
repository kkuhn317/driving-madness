using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] Vector3 rotationAmount;
    [SerializeField] Vector3 startingRotation;
    Quaternion rotationOfObject;

    // Start is called before the first frame update
    void Start()
    {
        transform.rotation = Quaternion.Euler(startingRotation);
    }

    // Update is called once per frame
    void Update()
    {
        rotationOfObject = Quaternion.Euler((rotationAmount * Time.deltaTime) + transform.eulerAngles);
        transform.rotation = rotationOfObject;
    }
}
