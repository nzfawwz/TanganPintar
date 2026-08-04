using UnityEngine;
using UnityEngine.SceneManagement;

public class CategoryButton : MonoBehaviour
{
    [SerializeField] private string categoryName;

    public void OpenCategory()
    {
        CategoryManager.SelectedCategory = categoryName;
        SceneManager.LoadScene("Ar_Kategori");
    }
}