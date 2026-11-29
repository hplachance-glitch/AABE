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