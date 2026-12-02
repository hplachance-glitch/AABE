/**
Handles the quit button interaction by ending application 
when the player selects the option to exit.
**/
using UnityEngine;

public class QuitButton : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
    }
}