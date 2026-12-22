using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLevel : MonoBehaviour
{
    void Start()
    {
        if (alreadyran == false) {
            alreadyran = true;
            currentindex = SceneManager.GetActiveScene().buildIndex;
            if (PlayerPrefs.GetInt("SavedLevelRemix", 0) < currentindex) {
                PlayerPrefs.SetInt("SavedLevelRemix", currentindex);
            }
            //print(PlayerPrefs.GetInt("SavedLevel", 0));
        }
        
    }

    private int currentindex = 0;
    private bool alreadyran = false;
}
