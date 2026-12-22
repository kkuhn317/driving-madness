using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fragilegun : MonoBehaviour
{
    public float power = 10.0f;
    public float radius = 5.0f;
    public float upForce = 1.0f;
    public GameObject bigExplosionPrefab;

    void OnTriggerEnter(Collider col)
    {
        //print(col.gameObject.name);
        Detonate();
    }
    void Detonate() {

        Instantiate(bigExplosionPrefab, transform.position, transform.rotation);
        Vector3 explosionPosition = transform.position;
        Collider[] colliders = Physics.OverlapSphere(explosionPosition, radius);
        foreach (Collider hit in colliders) {

            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(power, explosionPosition, radius, upForce, ForceMode.Impulse);
            }
            else
            {
                rb = hit.transform.root.GetComponent<Rigidbody>();
                if (rb != null){
                    rb.AddExplosionForce(power, explosionPosition, radius, upForce, ForceMode.Impulse);
                }
            }
            

        }
        Destroy(gameObject);
    }
}
