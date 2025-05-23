using UnityEngine;
using UnityEngine.UI;

public class LevelselectButton : MonoBehaviour
{
    public string SceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(LoadTargetScene);
        }
        void LoadTargetScene()
        {
            // Load the target scene using the SceneName variable
            UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
