/**
Handles UI button interactions. Stores an ordered collection of scene names and loads the
corresponding scene based on the index.
**/
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    public string[] scenes;

    public void LoadScene(int index)
    {
        SceneManager.LoadScene(scenes[index]);
    }
}