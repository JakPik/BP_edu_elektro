using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AudioPlayer: MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private List<AudioFile> _audioFiles;
    private Dictionary<string, AudioFile> _audioLibrary;
    private bool _playingLoop;
    private string _currentlyPlaying;

    void Awake()
    {
        _audioLibrary = new Dictionary<string, AudioFile>();
        for(int i = 0; i < _audioFiles.Count; i++)
        {
            _audioLibrary.Add(_audioFiles[i].key, _audioFiles[i]);
        }
    }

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

    public void StopSound()
    {
        _audioSource.Stop();
        _playingLoop = false;
        _currentlyPlaying = "";
    }
}

[Serializable]
public struct AudioFile
{
    public AudioClip audioClip;
    public AudioSource dedicatedAudioSource;
    public float pitchMin;
    public float pitchMax;
    public float volume;
    public bool loop;
    public string key;
}