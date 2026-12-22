using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class winoncollide : MonoBehaviour
{
    void Start()
    {
    nextlevelButton.SetActive(false);
    StartCoroutine(ShowTitle());
    }


    IEnumerator ShowTitle()
    {
        Scene currentScene = SceneManager.GetActiveScene ();
        string sceneName = currentScene.name;

        textobject.text = sceneName;

        //yield on a new YieldInstruction that waits for 2 seconds.
        yield return new WaitForSeconds(2);

        textobject.text = "";
    }
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == carname)
        {
            textobject.text = winmessage;
            nextlevelButton.SetActive(true);
        }
    }
    public string carname = "Car01";
    public Text textobject;
    public string winmessage = "You Win!";
    public GameObject nextlevelButton;
    
}
