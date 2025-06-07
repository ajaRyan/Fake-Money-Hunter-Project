using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public Animator transition; // Animator transisi
    public float transitionTime = 1f; // Durasi transisi
    public int sceneToLoad = -1; // Index scene yang ingin di-load (-1 = scene berikutnya)

    // Method ini dipanggil saat tombol ditekan (atur di OnClick)
    public void LoadNextLevel()
    {
        int targetScene = (sceneToLoad == -1) ? SceneManager.GetActiveScene().buildIndex + 1 : sceneToLoad;
        StartCoroutine(LoadLevel(targetScene));
    }

    IEnumerator LoadLevel(int levelIndex)
    {
        // Mulai animasi transisi
        transition.SetTrigger("Start");

        // Tunggu sampai animasi selesai
        yield return new WaitForSeconds(transitionTime);

        // Load scene yang dituju
        SceneManager.LoadScene(levelIndex);
    }
}
