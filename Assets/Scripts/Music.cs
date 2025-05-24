using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Music : MonoBehaviour
{
    private Sprite OnMusic;
    public Sprite OffMusic;
    public Button button;
    private bool IsOn = true;

    public AudioSource music;

    void Start()
    {
        OnMusic = button.image.sprite;
    }

    void Update()
    {
        
    }

    public  void ButtonClicked()
    {
        if (IsOn)
        {
            button.image.sprite = OffMusic;
            IsOn = false;
            //music.mute = true;
        }
        else
        {
            button.image.sprite = OnMusic;
            IsOn = true;
           // music.mute = false;
        }
    }

}
