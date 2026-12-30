using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;

    void Start()
    {
        ShowLevel();
    }

    void ShowLevel()
    {
        levelText.text = $"{GameProgress.WorldName} - Bölüm {GameProgress.Section}";
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    // Sadece deneme icin: Inspector'daki uc nokta menusunde cikar
    [ContextMenu("Deneme: Bolumu Bitir")]
    void TestComplete()
    {
        GameProgress.CompleteSection();
        ShowLevel();
    }

    [ContextMenu("Deneme: Kaydi Sil")]
    void TestReset()
    {
        PlayerPrefs.DeleteKey("bolum");
        ShowLevel();
    }
}