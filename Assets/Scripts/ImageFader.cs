/**
Controls the visibility of a UI image through a timed fading sequence.
Gradually increases the image's opacity, maintains its visibility
for a specified duration, and fades it back to transparency.
Uses a coroutine to manage the timing of each transition.
**/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

//AI CODE Generated but reviewed and understood
public class ImageFader : MonoBehaviour
{
    public Image targetImage;
    public float appearAfter = 1f;
    public float fadeInDuration = 0.5f;
    public float stayVisibleFor = 2f;
    public float fadeOutDuration = 1f;

    void Start()
    {
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        // initalize image as transparent
        SetAlpha(0f);
        yield return new WaitForSeconds(appearAfter);

        // gradually increase opacity
        for (float t = 0; t < fadeInDuration; t += Time.deltaTime)
        {
            SetAlpha(t / fadeInDuration);
            yield return null;
        }

        SetAlpha(1f);

        yield return new WaitForSeconds(stayVisibleFor);

        // gradually decreases opacity after time
        for (float t = 0; t < fadeOutDuration; t += Time.deltaTime)
        {
            SetAlpha(1f - (t / fadeOutDuration));
            yield return null;
        }

        SetAlpha(0f);
    }

    // updates image opacity with out modifying existing RGB values
    void SetAlpha(float a)
    {
        Color c = targetImage.color;
        c.a = a;
        targetImage.color = c;
    }
}