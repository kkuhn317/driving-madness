using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class restartondestroyed : MonoBehaviour
{
    void OnDisable()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
