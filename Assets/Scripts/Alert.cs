using UnityEngine;
using UnityEngine.UI;

public class Alert : MonoBehaviour
{
    public GameObject PopUp;
    public Button OpenButton;
    public Button CloseButton;
    public AudioSource AlertSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PopUp.SetActive(false);
        OpenButton.onClick.AddListener(OpenPopUp);
        CloseButton.onClick.AddListener(ClosePopUp);

        void OpenPopUp()
        {
            PopUp.SetActive(true);
            
                AlertSound.Play();
        }
        void ClosePopUp()
        {
            PopUp.SetActive(false);
            AlertSound.Stop();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
