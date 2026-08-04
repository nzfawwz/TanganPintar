using UnityEngine;
using System.Collections;

public class LogoFade : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    public float fadeDuration = 2f;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = timer / fadeDuration;
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }
}