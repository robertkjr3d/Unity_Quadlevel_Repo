using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] AudioSource audioSource;

    [SerializeField] AudioClip checkAudio;
    [SerializeField] AudioClip checkmateAudio;
    [SerializeField] AudioClip[] pieceMoves;



    private void Awake()
    {
        Instance = this;
    }

    private void Play(AudioClip clip)
    {
        if (PlayerPrefs.GetString(Consts.SOUND_SETTING, "ON") == "ON")
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void PlayMoveSound()
    {
        AudioClip clip = pieceMoves[Random.Range(0, pieceMoves.Length - 1)];
        Play(clip);
    }

    public void PlayCheckSound()
    {
        AudioClip clip = checkAudio;
        Play(clip);
    }

    internal void PlayCheckmateSound()
    {
        AudioClip clip = checkmateAudio;
        Play(clip);
    }
}
