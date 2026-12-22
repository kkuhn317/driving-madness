using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class LoadSave : MonoBehaviour
{
    public void LoadLastLevel()
    {
        leveltogoto = Convert.ToInt32(textinput.text) - 1;
        if (PlayerPrefs.GetInt("SavedLevelRemix", 0) >= leveltogoto) {
            if (killmusictag != "") {
                musics = GameObject.FindGameObjectsWithTag(killmusictag);
                foreach (GameObject music in musics)
                    {
                        Destroy(music);
                    }
        }
            SceneManager.LoadScene(leveltogoto);
        }
        else if (leveltogoto + 1 == secretnumber) {
            Destroy(blockwall);
        }
    }

    void Start() {
        maxlevelstr = Convert.ToString(PlayerPrefs.GetInt("SavedLevelRemix", 0) + 1);
        maxlevellabel.text = @"Continue From Level
or enter start code:
(Max Level " + maxlevelstr +")";
    }

    public string killmusictag;
    private GameObject[] musics;
    public InputField textinput;
    public Text maxlevellabel;
    int leveltogoto;
    string maxlevelstr;

    public int secretnumber;

    public GameObject blockwall;

}
