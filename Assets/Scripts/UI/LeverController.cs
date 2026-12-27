
using System.Collections;
using UnityEngine;

public class LeverController : MonoBehaviour
{
    private RectTransform leverRect;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    [Header("Lever Animation")]
    public float pullAngle = 0f;
    public float animationDuration = 0.2f;
    public float pullScale = 1.08f;

    private bool isAnimating = false;

    private void Awake()
    {
        leverRect = GetComponent<RectTransform>();

        originalRotation = leverRect.localRotation;
        originalScale = leverRect.localScale;
    }

    public void PullLever()
    {
        if (!isAnimating)
        {
            StartCoroutine(AnimateLever());
        }
    }

    private IEnumerator AnimateLever()
    {
        isAnimating = true;

        Quaternion pulledRotation =
            originalRotation * Quaternion.Euler(0, 0, pullAngle);

        Vector3 pulledScale = originalScale * pullScale;

        float elapsed = 0f;

        // Pull the lever towards the player.
        while (elapsed < animationDuration)
        {
            float t = elapsed / animationDuration;

            leverRect.localRotation = Quaternion.Slerp(
                originalRotation,
                pulledRotation,
                t
            );

            leverRect.localScale = Vector3.Lerp(
                originalScale,
                pulledScale,
                t
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        leverRect.localRotation = pulledRotation;
        leverRect.localScale = pulledScale;

        // Brief pause at the pulled position.
        yield return new WaitForSeconds(0.15f);

        elapsed = 0f;

        // Return the lever to its original position.
        while (elapsed < animationDuration)
        {
            float t = elapsed / animationDuration;

            leverRect.localRotation = Quaternion.Slerp(
                pulledRotation,
                originalRotation,
                t
            );

            leverRect.localScale = Vector3.Lerp(
                pulledScale,
                originalScale,
                t
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        leverRect.localRotation = originalRotation;
        leverRect.localScale = originalScale;

        isAnimating = false;
    }
}
