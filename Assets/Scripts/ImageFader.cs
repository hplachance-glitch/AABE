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
        SetAlpha(0f);
        yield return new WaitForSeconds(appearAfter);

        for (float t = 0; t < fadeInDuration; t += Time.deltaTime)
        {
            SetAlpha(t / fadeInDuration);
            yield return null;
        }
        SetAlpha(1f);

        yield return new WaitForSeconds(stayVisibleFor);

        for (float t = 0; t < fadeOutDuration; t += Time.deltaTime)
        {
            SetAlpha(1f - (t / fadeOutDuration));
            yield return null;
        }
        SetAlpha(0f);
    }

    void SetAlpha(float a)
    {
        Color c = targetImage.color;
        c.a = a;
        targetImage.color = c;
    }
}