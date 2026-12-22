using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class destroycar : MonoBehaviour
{
    void hardRestartGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void OnTriggerEnter (Collider col)
    {
        //print(col.gameObject.tag);
        if (col.gameObject.tag == "destroy") {
            hardRestartGame();
        }
        
    }
    void Update() {
        if (Input.GetKeyDown(KeyCode.R)) {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
