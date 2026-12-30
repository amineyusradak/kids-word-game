using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoundManager : MonoBehaviour
{
    [Header("Baglantilar")]
    [SerializeField] private LetterSpawner spawner;
    [SerializeField] private WordBox wordBox;

    [Header("Resim ipucu")]
    [SerializeField] private Image wordImage;
    [SerializeField] private TMP_Text hintText;

    [Header("Bolum")]
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private int wordsPerSection = 5;

    public string CurrentTarget { get; private set; }

    private static readonly CultureInfo tr = new CultureInfo("tr-TR");
    private int correctWords = 0;
    private Sprite[] pictures;
    private int lastIndex = -1;

    void Awake()
    {
        TRWords.Load();
        pictures = Resources.LoadAll<Sprite>("WordImages");
    }

    void Start()
    {
        if (!spawner || !wordBox || !wordImage || !hintText || !progressText || pictures.Length == 0)
        {
            Debug.LogError("[RoundManager] Inspector'da bos kutu var ya da WordImages klasorunde resim yok.");
            return;
        }

        StartNewRound();
    }

    public void StartNewRound()
    {
        // Ayni resim art arda gelmesin
        int index;
        do
        {
            index = Random.Range(0, pictures.Length);
        } while (pictures.Length > 1 && index == lastIndex);
        lastIndex = index;

        // Resmin adi = hedef kelime
        CurrentTarget = pictures[index].name;
        wordImage.sprite = pictures[index];
          ShowTyped("");
        progressText.text = $"Kelime {correctWords + 1}/{wordsPerSection}";

        spawner.StartRound(WordRoundFactory.CreateFor(CurrentTarget, GetDistractorCount(GameProgress.Current)));
        Debug.Log($"Target: {CurrentTarget}");
    }

    public void OnCorrectWord()
    {
        correctWords++;

        // Bolum bitti: kaydet ve acilis ekranina don
        if (correctWords >= wordsPerSection)
        {
            GameProgress.CompleteSection();
            SceneManager.LoadScene("MainMenu");
            return;
        }

        StartNewRound();
    }

        // Toplanan harfleri bosluklara yazar: "K E _ _"
    public void ShowTyped(string typed)
    {
        string text = typed;

        // Hic harf yokken ilk harf soluk gorunur: ipucu
        if (typed == "")
            text = "<alpha=#55>" + CurrentTarget.Substring(0, 1).ToUpper(tr) + "<alpha=#FF>";

        int shown = Mathf.Max(typed.Length, 1);
        text += new string('_', CurrentTarget.Length - shown);

        hintText.text = "<cspace=0.25em>" + text;
    }

    // Bolum arttikca daha cok yanlis harf duser
    int GetDistractorCount(int lv)
    {
        if (lv < 3) return 2;
        if (lv < 6) return 3;
        if (lv < 10) return 4;
        return 5;
    }
}