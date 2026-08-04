using UnityEngine;

public class CategoryFilter : MonoBehaviour
{
    [Header("Category Parents")]
    public GameObject Hewan;
    public GameObject Buah;
    public GameObject Bangunan;
    public GameObject Angka;
    public GameObject Benda;

    void Start()
    {
        // Matikan semua kategori dulu
        Hewan.SetActive(false);
        Buah.SetActive(false);
        Bangunan.SetActive(false);
        Angka.SetActive(false);
        Benda.SetActive(false);

        switch (CategoryManager.SelectedCategory)
        {
            case "Hewan":
                Hewan.SetActive(true);
                break;

            case "Buah":
                Buah.SetActive(true);
                break;

            case "Bangunan":
                Bangunan.SetActive(true);
                break;

            case "Angka":
                Angka.SetActive(true);
                break;

            case "Benda":
                Benda.SetActive(true);
                break;

            default:
                Debug.LogWarning("Kategori tidak ditemukan!");
                break;
        }
    }
}