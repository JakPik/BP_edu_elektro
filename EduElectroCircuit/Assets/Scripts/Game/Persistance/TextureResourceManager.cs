/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: TextureResourceManager
 */

using UnityEngine;

/// <summary>
/// Provides methods for loading texture resources from Unity's Resources folder.
/// </summary>
public static class TextureResourceManager
{
    /// <summary>
    /// Loads a texture resource from the specified path.
    /// </summary>
    /// <param name="path">Resource path of the texture, relative to the Resources folder.</param>
    /// <returns>The loaded texture, or <see langword="null"/> if no matching resource is found.</returns>
    public static Texture2D LoadTextureResource(string path)
    {
        return Resources.Load<Texture2D>(path);
    }
}