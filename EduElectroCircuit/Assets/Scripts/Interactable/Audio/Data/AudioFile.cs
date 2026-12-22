/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: AudioFile
 */

using System;
using UnityEngine;

/// <summary>
/// Stores audio playback settings, including the audio clip, playback source,
/// pitch range, volume, looping option, and identifier.
/// </summary>
[Serializable]
public struct AudioFile
{
    /// <summary>
    /// Audio clip to play.
    /// </summary>
    public AudioClip audioClip;

    /// <summary>
    /// Dedicated audio source used to play the clip.
    /// </summary>
    public AudioSource dedicatedAudioSource;

    /// <summary>
    /// Minimum pitch value used during playback.
    /// </summary>
    public float pitchMin;

    /// <summary>
    /// Maximum pitch value used during playback.
    /// </summary>
    public float pitchMax;

    /// <summary>
    /// Playback volume.
    /// </summary>
    public float volume;

    /// <summary>
    /// Indicates whether the audio clip should loop during playback.
    /// </summary>
    public bool loop;

    /// <summary>
    /// Identifier used to reference the audio file.
    /// </summary>
    public string key;
}