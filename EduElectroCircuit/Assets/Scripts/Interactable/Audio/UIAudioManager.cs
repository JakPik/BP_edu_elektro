/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: UIAudioManager
 */

using UnityEngine;

public class UIAudioManager: MonoBehaviour
{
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

    public void PlayButtonHover()
    {
        _audioPlayer.PlaySound(_buttonHover);
    }

    public void PlayButtonClick()
    {
        _audioPlayer.PlaySound(_buttonClick);
        
    }

    public void PlayToggle(bool toggled)
    {
        _audioPlayer.PlaySound(toggled ? _buttonToggleOn : _buttonToggleOff);
        
    }

    public void PlaySlide(bool slideIn)
    {
        _audioPlayer.PlaySound(slideIn ? _panelSlideIn : _panelSlideOut);
        
    }
}