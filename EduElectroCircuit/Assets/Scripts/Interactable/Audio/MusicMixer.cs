/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: MusicMixer
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class MusicMixer : MonoBehaviour
{
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private List<AudioFile> _audioFiles;
    public static MusicMixer Instance {get; private set;}

    private int _playAudioID;

    private const float MaxSilenceDuration = 180;
    private const float MinSilenceDuration = 20;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
            _playAudioID = Random.Range(0, _audioFiles.Count);
            StartCoroutine(PlayMusic());
        }
        else
        {
            Destroy(this);
        }
    }

    private IEnumerator PlayMusic()
    {
        _playAudioID++;
        _playAudioID = _playAudioID >= _audioFiles.Count ? 0 : _playAudioID;
        StartMusic();
        while (_musicSource.isPlaying)
        {
            yield return null;
        }
        yield return new WaitForSeconds(Mathf.Floor(Random.Range(MinSilenceDuration,MaxSilenceDuration)));
        StartCoroutine(PlayMusic());
    }

    private void StartMusic()
    {
        _musicSource.clip = _audioFiles[_playAudioID].audioClip;
        _musicSource.volume = _audioFiles[_playAudioID].volume;
        _musicSource.Play();
    }
}
 