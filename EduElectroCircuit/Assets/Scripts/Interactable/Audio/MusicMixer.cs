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

/// <summary>
/// Manages background music playback across scene transitions.
/// Randomly selects music tracks and plays them with configurable silence intervals
/// between tracks.
/// </summary>
public class MusicMixer : MonoBehaviour
{
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private List<AudioFile> _audioFiles;

    /// <summary>
    /// Provides access to the active music mixer instance.
    /// </summary>
    public static MusicMixer Instance {get; private set;}

    private int _playAudioID;

    private const float MaxSilenceDuration = 180;
    private const float MinSilenceDuration = 20;

    /// <summary>
    /// Initializes the music mixer, selects an initial track,
    /// and starts background music playback.
    /// Ensures that only one persistent instance exists.
    /// </summary>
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

    /// <summary>
    /// Plays the next music track and waits for a random silence interval
    /// before starting another track.
    /// </summary>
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
 