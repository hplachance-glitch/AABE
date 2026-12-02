using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class PlayerHealEffect : MonoBehaviour
{
    // visual feedback
    public Image damageOverlay;

    // controls duration and opacity of flash
    public float flashDuration = 0.3f;
    public float flashAlpha = 0.35f;

    // coroutine of both
    private Coroutine flashCoroutine;
    private Coroutine shakeCoroutine;

    
    void Start()
    {
        // initialize heal overly as transparent until player takes damage
        Color color = damageOverlay.color;
        color.a = 0f;
        damageOverlay.color = color;
    }

    // restarts heal effects when player interacts with health pickup, cancels previous effects
    public void PlayHealEffects()
    {
        
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }

        // starts heal flash
        flashCoroutine = StartCoroutine(HealFlash());
    }

    // displays overlay and gradually fades it
    IEnumerator HealFlash()
    {
        Color color = damageOverlay.color;
        color.a = flashAlpha;
        damageOverlay.color = color;

        float elapsed = 0f;

        // AI GENERATED
        // loop to gradually reduce opacity
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;

            color.a = Mathf.Lerp(
                flashAlpha,
                0f,
                elapsed / flashDuration
            );

            damageOverlay.color = color;

            yield return null;
        }

        // sets overlay to transparent once effects finish
        color.a = 0f;
        damageOverlay.color = color;
        flashCoroutine = null;
    }
    // END AI GENERATION
}
