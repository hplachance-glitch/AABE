/**
Provides visual feedback when the player takes damage through a
temporary screen overlay and camera shake animation. Uses coroutines
to control effect timing and prevents overlapping effects when the
player takes consecutive hits.
**/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDamageEffect : MonoBehaviour
{
    // visual feedback
    public Image damageOverlay;
    public Animator cameraAnimator;

    // controls duration and opacity of flash
    public float flashDuration = 0.3f;
    public float flashAlpha = 0.35f;

    public float shakeDuration = 0.5f;

    // creates courotine of both 
    private Coroutine flashCoroutine;
    private Coroutine shakeCoroutine;

    void Start()
    {
        // initialize damage overly as transparent until player takes damage
        Color color = damageOverlay.color;
        color.a = 0f;
        damageOverlay.color = color;
    }

    // restarts damage effects when player takes damage, cancels previous effects
    public void PlayDamageEffects()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }

        // starts damage flash and camera shake
        flashCoroutine = StartCoroutine(DamageFlash());
        shakeCoroutine = StartCoroutine(PlayShake());
    }

    // displays overlay and gradually fades it
    IEnumerator DamageFlash()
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

    IEnumerator PlayShake()
    {
        // plays shake animation
        cameraAnimator.Play("Shake", 0, 0f);

        yield return new WaitForSeconds(0.2f);

        // returns to idle after elapsed time
        cameraAnimator.Play("Idle");

        shakeCoroutine = null;
    }
}
