/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: AudioFile
 */

using System;
using UnityEngine;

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