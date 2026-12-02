/**
Controls the timed fade-out of a UI panel using a CanvasGroup.
Keeps the panel visible for a specified duration before gradually
reducing its opacity and deactivating it once the transition is complete.
**/
using System.Collections;
using UnityEngine;

//AI CODE Generated but reviewed and understood
public class PanelFader : MonoBehaviour
{
    public CanvasGroup panel;
    public float delay = 2f;
    public float fadeDuration = 1f;

    void Start()
    {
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
        panel.gameObject.SetActive(false);
    }
}