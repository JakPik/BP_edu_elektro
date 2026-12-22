/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: AudioPlayer
 */

using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Manages audio playback using a collection of audio clips identified by unique keys.
/// Supports configurable volume, pitch variation, looping, and dedicated audio sources.
/// </summary>
public class AudioPlayer: MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private List<AudioFile> _audioFiles;
    private Dictionary<string, AudioFile> _audioLibrary;
    private bool _playingLoop;
    private string _currentlyPlaying;

    /// <summary>
    /// Initializes the audio library using the configured audio files.
    /// </summary>
    void Awake()
    {
        _audioLibrary = new Dictionary<string, AudioFile>();
        for(int i = 0; i < _audioFiles.Count; i++)
        {
            _audioLibrary.Add(_audioFiles[i].key, _audioFiles[i]);
        }
    }

    /// <summary>
    /// Plays the audio clip associated with the specified key.
    /// Uses the clip's configured playback settings and avoids restarting
    /// a loop that is already playing.
    /// </summary>
    /// <param name="key">Identifier of the audio clip to play.</param>
    public void PlaySound(string key)
    {
        if(_audioLibrary.TryGetValue(key, out AudioFile audioFile))
        {
            if(audioFile.loop)
            {
                if(key == _currentlyPlaying) return;
                _playingLoop = true;
                _currentlyPlaying = key;
            }
            AudioSource audioSource;
            if(audioFile.dedicatedAudioSource != null) audioSource = audioFile.dedicatedAudioSource;
            else audioSource = _audioSource;
            audioSource.clip = audioFile.audioClip;
            audioSource.pitch = Random.Range(audioFile.pitchMin, audioFile.pitchMax);
            audioSource.volume = audioFile.volume;
            audioSource.loop = audioFile.loop;
            audioSource.Play();
        }
        else
        {
            Logger.Log(this.name, "AudioPlayer", "Audio file with key: " + key + "could not be found.", LogType.ERROR);
        }
    }

    /// <summary>
    /// Stops audio playback and resets the current loop tracking state.
    /// </summary>
    public void StopSound()
    {
        _audioSource.Stop();
        _playingLoop = false;
        _currentlyPlaying = "";
    }
}