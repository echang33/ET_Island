/*
 * MainMenuCursor.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Unlocks and shows the mouse cursor while the main menu is active.
 */

using UnityEngine;

public class MainMenuCursor : MonoBehaviour
{
    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}