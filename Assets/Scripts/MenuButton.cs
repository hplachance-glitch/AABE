using UnityEngine;
using UnityEngine.SceneManagement;

public class SpecificSceneButton : MonoBehaviour
{
    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}