using System.Collections.Generic;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [Header("Refs (Inspector’dan atabilir ya da auto-wire)")]
    [SerializeField] private LetterSpawner spawner;
    [SerializeField] private WordBox wordBox;

    [Header("Level")]
    [SerializeField] private int level = 1;
    private int correctWords = 0;

    private readonly Queue<string> recent = new Queue<string>();
    private const int Keep = 30;

    void Awake()
    {
        // Dış sözlük (Resources/words_tr.txt) yüklensin
        TRWords.Load();

        // Oto-bağla (Inspector boşsa)
        if (!spawner) spawner = FindObjectOfType<LetterSpawner>(true);
        if (!wordBox) wordBox = FindObjectOfType<WordBox>(true);
    }

    void Start()
    {
        if (!spawner || !wordBox)
        {
            Debug.LogError("[RoundManager] Spawner veya WordBox bulunamadı. Inspector’dan sürükle veya sahnede var mı kontrol et.");
            return;
        }

        StartNewRound();
    }

    // Editörde değer değişince de auto-wire dene
    void OnValidate()
    {
        if (!spawner) spawner = FindObjectOfType<LetterSpawner>(true);
        if (!wordBox) wordBox = FindObjectOfType<WordBox>(true);
    }

    [ContextMenu("Start New Round (Manual)")]
    public void StartNewRound()
    {
        var p = GetLevelParams(level);

        WordRound round;
        int guard = 0;
        do
        {
            round = WordRoundFactory.Create(p.min, p.max, p.dist);
        } while (recent.Contains(round.target) && guard++ < 20);

        recent.Enqueue(round.target);
        while (recent.Count > Keep) recent.Dequeue();

        spawner.StartRound(round); // LetterSpawner’daki kuyruğa harfleri gönderir
        Debug.Log($"Target: {round.target}");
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

    (int min, int max, int dist) GetLevelParams(int lv)
    {
        if (lv < 3) return (3, 5, 2);
        if (lv < 6) return (4, 6, 3);
        if (lv < 10) return (5, 7, 4);
        return (6, 8, 5);
    }
}
