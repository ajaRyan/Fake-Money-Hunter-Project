using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlLVL2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RestarGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void back()
    {
        SceneManager.LoadScene("SelectLevel");
    }
}