using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{

    public Animator transition; // Reference to the Animator for transitions
    public float transitionTime = 1f; // Duration of the transition animation

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            LoadNextLevel();
        }
    }
    
    public void LoadNextLevel()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 1));
     }

    IEnumerator LoadLevel(int LevelIndex)
    {
        //Start Animation
        transition.SetTrigger("Start");

        //Wait for the animation to finish
        yield return new WaitForSeconds(transitionTime); // Adjust the wait time as needed

        // Load the level
        SceneManager.LoadScene(LevelIndex);
    }
}
