/**
Controls the end credits sequence by displaying a UI panel,
gradually fading it out, and returning the player to the main menu
after the sequence is complete.
**/
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

//AI CODE Generated but reviewed and understood
public class EndCredits : MonoBehaviour
{
    // canvas panel for opacity 
    public CanvasGroup panel;
    public float delay = 2f;
    public float fadeDuration = 1f;

    void Start()
    {
        // restore normal game time in case previous scene paused
        Time.timeScale = 1f; 
        StartCoroutine(FadeOut());
    }

    // maintains visibility for specific duration 
    IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(delay);

        float elapsed = 0f;

        // gradually decrease panel's opacity based on proportion of time elapsed
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            panel.alpha = 1f - (elapsed / fadeDuration);
            yield return null;
        }

        // ensure panel is fully transparent before waiting, and then transition to main menu
        panel.alpha = 0f;
        panel.blocksRaycasts = false; 

        yield return new WaitForSeconds(1f);
        GoToScene("MainMenu");
    }

    // load scene
    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}