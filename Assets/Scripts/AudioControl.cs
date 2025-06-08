using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioControl : MonoBehaviour
{
    public void MuteHandler(bool mute)
    {
        if (mute)
        {
            AudioListener.volume = 0;
        }
        else
        {
            AudioListener.volume = 1;
        }
    }
}
