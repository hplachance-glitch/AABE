using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

//AI CODE Generated but reviewed and understood
public class EndCredits : MonoBehaviour
{
    public CanvasGroup panel;
    public float delay = 2f;
    public float fadeDuration = 1f;

    void Start()
    {
        Time.timeScale = 1f; 
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(delay);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            panel.alpha = 1f - (elapsed / fadeDuration);
            yield return null;
        }

        panel.alpha = 0f;
        panel.blocksRaycasts = false; 

        yield return new WaitForSeconds(1f);
        GoToScene("MainMenu");
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}