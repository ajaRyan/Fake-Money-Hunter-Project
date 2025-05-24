using UnityEngine;

public class Music : MonoBehaviour
{
    [SerializeField] AudioSource music;
    public void PlayMusic()
    {
        music.Play();
    }

    public void OffMusic()
    {
        music.Stop();
    }

}
