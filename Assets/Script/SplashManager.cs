using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashManager : MonoBehaviour
{
    public float splashTime = 3f;

    void Start()
    {
        Invoke(nameof(LoadHome), splashTime);
    }

    void LoadHome()
    {
        SceneManager.LoadScene("Home");
    }
}