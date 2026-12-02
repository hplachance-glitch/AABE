/**
Manages the player's weapon viewmodel animations by displaying
sequences of textures through a RawImage component. Supports shooting,
reloading, and sliding animations using coroutines to control frame
timing, animation transitions, and looping behavior.
**/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

//AI CODE Generated but reviewed and understood
public class ViewmodelAnimation : MonoBehaviour
{
    [Header("References")]
    // raw image UI component
    public RawImage targetRawImage; 

    [Header("Animation States")]
    // sequences with each weapon animation
    public Texture[] Reloadframes;
    public Texture[] shootframes;
    public Texture[] slideframes;

    // temporary array used to hold whatever animation is currently active
    private Texture[] animationFrames; 

    [Header("Settings")]
    // time delay between each frame
    public float frameRate = 0.1f;    

    public bool loop = true;          

    public void Start()
    {
        if (targetRawImage == null)
        {
            targetRawImage = GetComponent<RawImage>(); //[cite: 2]
        }
    }

    // selects and plays weapons reload animation
    public void PlayReloadAnimation()
    {
        animationFrames = Reloadframes;
        PlayCustomAnimation();
    }

    // selects and plays weapon shooing animation
    public void PlayShootAnimation()
    {
        animationFrames = shootframes;
        PlayCustomAnimation();
    }

    // selects and plays sliding animation without interupting reload
    public void PlaySlideAnimation()
    {
        if (animationFrames == Reloadframes) return;
        animationFrames = slideframes;
        PlayCustomAnimation();
    }

    // plays selected animation if texture sequence exists
    public void PlayCustomAnimation()
    {
        if (animationFrames != null && animationFrames.Length > 0)
        {
            // Stop any existing animation coroutines first if needed, then start[cite: 2]
            StopAllCoroutines();
            StartCoroutine(PlayAnimationCoroutine()); //[cite: 2]
        }
    }

    // displays animation coroutine
    private IEnumerator PlayAnimationCoroutine()
    {
        // begins from first fram in list
        int index = 0;

        while (true)
        {
            // set the current texture
            targetRawImage.texture = animationFrames[index]; 

            // ,ove to the next frame
            index++; 

            // handle looping or stopping at the end
            if (index >= animationFrames.Length)
            {
                if (loop) 
                {
                    index = 0; 
                }
                else
                {
                    // Stop the coroutine if not looping
                    animationFrames = null;
                    yield break;
                }
            }

            // Wait for the specified interval
            yield return new WaitForSeconds(frameRate);
        }
    }
}