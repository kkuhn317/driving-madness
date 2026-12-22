using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour {

    private AudioSource newmusic;
    private AudioSource oldmusic;

    void Awake()
    {
        GameObject.DontDestroyOnLoad(gameObject);
        GameObject[] musics = GameObject.FindGameObjectsWithTag("music");
        foreach (GameObject music in musics)
        {
            if (music != gameObject)
            {
                //print("objects are different");
                oldmusic = music.GetComponent<AudioSource>();
                newmusic = gameObject.GetComponent<AudioSource>();
                if (newmusic.clip == oldmusic.clip)
                {
                    //print("same music detected");
                    Destroy(gameObject);
                }
                else
                {
                    //print("different music detected");
                    Destroy(music);
                }
            }

        }
    }
}
