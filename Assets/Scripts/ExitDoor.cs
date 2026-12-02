/**
Manages level progression by loading the next scene when the
player enters the exit door's trigger. Uses an ordered array of
scene names to determine the next level and prevents repeated
scene-loading requests.
**/
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    // stores scene names in order
    public string[] scenes;
    private bool isLoading = false;

    // initiates scene transition when player enters the exit trigger
    private void OnTriggerEnter(Collider other)
    {
        if (!isLoading && other.CompareTag("Player"))
        {
            isLoading = true;
            LoadNextScene();
        }
    }

    public void LoadNextScene()
    {
        // finds current scene 
        string currentScene = SceneManager.GetActiveScene().name;

        // find next scene in list and loads
        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i] == currentScene)
            {
                int nextIndex = i + 1;
                if (nextIndex < scenes.Length)
                {
                    SceneManager.LoadScene(scenes[nextIndex]);
                }
                return;
            }
        }

    }
}