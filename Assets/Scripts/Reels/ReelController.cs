
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("Reel Symbols")]
    public Image topSymbol;
    public Image middleSymbol;
    public Image bottomSymbol;

    [Header("Spin Settings")]
    public float spinSpeed = 0.08f;

    public int ResultIndex { get; private set; }

    public IEnumerator Spin(float duration, Sprite[] symbols)
    {
        float elapsed = 0f;

        // Randomize all three visible symbols while spinning.
        while (elapsed < duration)
        {
            topSymbol.sprite = GetRandomSymbol(symbols);
            middleSymbol.sprite = GetRandomSymbol(symbols);
            bottomSymbol.sprite = GetRandomSymbol(symbols);

            yield return new WaitForSeconds(spinSpeed);
            elapsed += spinSpeed;
        }

        // Select the final result.
        ResultIndex = Random.Range(0, symbols.Length);

        middleSymbol.sprite = symbols[ResultIndex];

        // Display random symbols above and below the result.
        topSymbol.sprite = GetRandomSymbol(symbols);
        bottomSymbol.sprite = GetRandomSymbol(symbols);
    }

    private Sprite GetRandomSymbol(Sprite[] symbols)
    {
        return symbols[Random.Range(0, symbols.Length)];
    }
}
