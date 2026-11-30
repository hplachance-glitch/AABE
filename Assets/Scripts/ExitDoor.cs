using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    public string[] scenes;
    private bool isLoading = false;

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
        string currentScene = SceneManager.GetActiveScene().name;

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