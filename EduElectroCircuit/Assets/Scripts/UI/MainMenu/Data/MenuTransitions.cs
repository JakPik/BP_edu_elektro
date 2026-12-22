/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: MenuTransitions
 */

/// <summary>
/// Defines the available transitions between game menus and UI panels.
/// </summary>
public enum MenuTransitions
{
    TO_GAME,
    MAIN_MENU_TO_CONTINUE_GAME,
    MAIN_MENU_TO_LEVELS,
    LEVELS_TO_MAIN_MENU,
    SETTINGS_TO_MENU,
    MENU_TO_SETTINGS,
    SHOW_LEVEL_END_PANEL
}