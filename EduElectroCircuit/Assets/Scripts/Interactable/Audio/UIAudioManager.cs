/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: UIAudioManager
 */

using UnityEngine;

/// <summary>
/// Manages UI sound effects and provides centralized playback
/// for button interactions, toggle changes, and panel transitions.
/// </summary>
public class UIAudioManager: MonoBehaviour
{
    /// <summary>
    /// Provides access to the active UI audio manager instance.
    /// </summary>
    public static UIAudioManager Instance {get; private set;}

    [SerializeField] protected AudioPlayer _audioPlayer;
    [SerializeField] private string _buttonHover;
    [SerializeField] private string _buttonClick;
    [SerializeField] private string _buttonToggleOn;
    [SerializeField] private string _buttonToggleOff;
    [SerializeField] private string _panelSlideIn;
    [SerializeField] private string _panelSlideOut;

    private void Awake() {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
        }
        else
        {
            Destroy(this);
        }
    }

    /// <summary>
    /// Plays the sound configured for button hover interactions.
    /// </summary>
    public void PlayButtonHover()
    {
        _audioPlayer.PlaySound(_buttonHover);
    }

    /// <summary>
    /// Plays the sound configured for button click interactions.
    /// </summary>
    public void PlayButtonClick()
    {
        _audioPlayer.PlaySound(_buttonClick);
        
    }

    /// <summary>
    /// Plays the sound corresponding to the specified toggle state.
    /// </summary>
    /// <param name="toggled">
    /// Indicates whether the toggle is switched on or off.
    /// </param>
    public void PlayToggle(bool toggled)
    {
        _audioPlayer.PlaySound(toggled ? _buttonToggleOn : _buttonToggleOff);
        
    }

    /// <summary>
    /// Plays the sound corresponding to the specified panel transition.
    /// </summary>
    /// <param name="slideIn">
    /// Indicates whether the panel is sliding in or out.
    /// </param>
    public void PlaySlide(bool slideIn)
    {
        _audioPlayer.PlaySound(slideIn ? _panelSlideIn : _panelSlideOut);
        
    }
}