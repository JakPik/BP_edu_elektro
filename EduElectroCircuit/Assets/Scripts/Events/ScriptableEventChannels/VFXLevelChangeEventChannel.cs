/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomCommandEventChannel
 */

using System;
using UnityEngine;


[CreateAssetMenu(fileName = "VFXLevelChangeEventChannel", menuName = "Events/VFXLevelChangeEventChannel")]
public class VFXLevelChangeEventChannel : GenericEventChannel<VFXLevelChange>
{
}