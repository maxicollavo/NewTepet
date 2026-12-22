using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGSound : MonoBehaviour
{
    public ScenesManager scenesManager;
    public static BGSound instance;
    [SerializeField] AudioSource bgAudio;
    [SerializeField] AudioSource bgAudio2;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (bgAudio2 != null && !bgAudio2.isPlaying)
            {
                bgAudio2.Play();
            }
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void PlayBG()
    {
        if (bgAudio != null && !bgAudio.isPlaying)
        {
            bgAudio.Play();
        }
    }
}
