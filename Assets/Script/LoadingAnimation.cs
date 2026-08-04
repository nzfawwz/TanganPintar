using UnityEngine;
using TMPro;
using System.Collections;

public class LoadingAnimation : MonoBehaviour
{
    private TMP_Text loadingText;

    void Start()
    {
        loadingText = GetComponent<TMP_Text>();
        StartCoroutine(AnimateLoading());
    }

    IEnumerator AnimateLoading()
    {
        while (true)
        {
            loadingText.text = "Memuat";
            yield return new WaitForSeconds(0.4f);

            loadingText.text = "Memuat.";
            yield return new WaitForSeconds(0.4f);

            loadingText.text = "Memuat..";
            yield return new WaitForSeconds(0.4f);

            loadingText.text = "Memuat...";
            yield return new WaitForSeconds(0.4f);
        }
    }
}