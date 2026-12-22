using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Infection : MonoBehaviour
{

    public Texture infectpic;
    public string carname = "Car01";
    public AudioSource sound;
    Renderer m_Renderer;

    void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.name == carname)
        {
            GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();
            foreach (GameObject go in allObjects) {
                m_Renderer = go.GetComponent<Renderer>();
                if (m_Renderer) {
                    m_Renderer.material.SetTexture("_MainTex", infectpic);
                }
                
            }
            sound.Play();
            Destroy(gameObject);
        }
    }
}
