using UnityEngine;

public class ExitGame : MonoBehaviour
{
    public void QuitGame()
    {
        // Untuk Android
#if UNITY_ANDROID
        Application.Quit();
#elif UNITY_EDITOR
        // Untuk Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Untuk Windows Standalone
        Application.Quit();
#endif

        Debug.Log("Keluar dari game...");
    }
}
