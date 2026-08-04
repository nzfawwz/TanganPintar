using UnityEngine;
using UnityEngine.SceneManagement;

public class KategoriUI : MonoBehaviour
{
    public void BackToHome()
    {
        SceneManager.LoadScene("Home");
    }
}