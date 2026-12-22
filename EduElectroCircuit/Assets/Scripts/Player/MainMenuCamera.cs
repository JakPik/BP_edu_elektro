/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: MainMenuCamera
 */

using UnityEngine;

/// <summary>
/// Rotates the menu camera horizontally at a constant speed
/// to create a continuous background animation.
/// </summary>
public class MainMenuCamera : MonoBehaviour
{
    [SerializeField] private float _animSpeed;
    private float _angleY = 0f;

    /// <summary>
    /// Initializes the camera's starting horizontal angle to a random value.
    /// </summary>
    void Awake()
    {
        _angleY = Random.Range(0, 359);
    }

    /// <summary>
    /// Updates the camera's horizontal rotation based on the configured animation speed.
    /// Preserves the current vertical and depth rotation and wraps the angle
    /// when it reaches a full rotation.
    /// </summary>
    void Update()
    {
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, _angleY, transform.rotation.eulerAngles.z);
        _angleY += Time.deltaTime * _animSpeed;
        if(_angleY >= 360) _angleY = _angleY - 360;
    }
}