using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoundManager : MonoBehaviour
{
    [Header("Baglantilar")]
    [SerializeField] private LetterSpawner spawner;
    [SerializeField] private WordBox wordBox;

    [Header("Resim ipucu")]
    [SerializeField] private Image wordImage;
    [SerializeField] private TMP_Text hintText;

    [Header("Level")]
    [SerializeField] private int level = 1;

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
        if (!spawner || !wordBox || !wordImage || !hintText || pictures.Length == 0)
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
        hintText.text = BuildHint(CurrentTarget);

        spawner.StartRound(WordRoundFactory.CreateFor(CurrentTarget, GetDistractorCount(level)));
        Debug.Log($"Target: {CurrentTarget}");
    }

    public void OnCorrectWord()
    {
        correctWords++;

        if (correctWords % 3 == 0)
        {
            level++;
        }

        Debug.Log($"Dogru kelime: {correctWords} | Level: {level}");
        StartNewRound();
    }

    // "kedi" -> "K _ _ _"
    string BuildHint(string word)
    {
        string hint = word.Substring(0, 1).ToUpper(tr);
        for (int i = 1; i < word.Length; i++) hint += " _";
        return hint;
    }

    // Level arttikca daha cok yanlis harf duser
    int GetDistractorCount(int lv)
    {
        if (lv < 3) return 2;
        if (lv < 6) return 3;
        if (lv < 10) return 4;
        return 5;
    }
}