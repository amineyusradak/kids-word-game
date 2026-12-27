using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Globalization;

public class LetterSpawner : MonoBehaviour
{
    public GameObject letterPrefab;
    public RectTransform spawnArea;
    public float fallSpeed = 150f;
    public float spawnInterval = 2f;
    public int lettersPerSpawn = 2;
    public int numberOfColumns = 5;
    public Transform letterParent;

    // 🔹 EKLEMELER: Round kuyruğu (istersen kapatmak için useRoundQueue)
    [SerializeField] private bool useRoundQueue = true;
    private readonly Queue<char> _roundQueue = new Queue<char>();
    private WordRound _currentRound;
    static readonly CultureInfo tr = new CultureInfo("tr-TR");

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnLetters();
            timer = 0f;
        }
    }

    // 🔹 EKLEMELER: Dışarıdan tur başlatmak için (RoundManager vs.)
    public void StartRound(WordRound round)
    {
        _currentRound = round;
        FillQueue();
    }

    void FillQueue()
    {
        _roundQueue.Clear();
        if (_currentRound == null || _currentRound.letters == null) return;

        foreach (var c in _currentRound.letters)
        {
            var up = tr.TextInfo.ToUpper(c.ToString())[0];
            _roundQueue.Enqueue(up);
        }
    }

    // 🔹 EKLEMELER: Elle harf beslemek istersen
    public void FeedLetters(IEnumerable<char> letters)
    {
        foreach (var c in letters)
        {
            var up = tr.TextInfo.ToUpper(c.ToString())[0];
            _roundQueue.Enqueue(up);
        }
    }

    void SpawnLetters()
    {
        float canvasWidth = spawnArea.rect.width;
        float cellWidth = canvasWidth / numberOfColumns;
        List<int> usedColumns = new List<int>();

        for (int i = 0; i < lettersPerSpawn; i++)
        {
            int col;
            do
            {
                col = Random.Range(0, numberOfColumns);
            } while (usedColumns.Contains(col));
            usedColumns.Add(col);

            float xPos = spawnArea.rect.xMin + cellWidth * col + cellWidth / 2;
            Vector3 spawnPos = spawnArea.TransformPoint(new Vector3(xPos, 0f, 0f));

            GameObject newLetter = Instantiate(letterPrefab, spawnPos, Quaternion.identity, letterParent);

            // Türkçe harf ve sesli ağırlık (ORJİNALİN DURUYOR)
            string sesli = "AEIİOÖUÜ";
            string sessiz = "BCÇDFGĞHJKLMNPRSŞTVYZ";
            if (useRoundQueue && _roundQueue.Count == 0)
            {
                FillQueue();
            }
            // 🔹 DEĞİŞİKLİK: Önce kuyruktan çek; boşsa eski rastgele mantık
            char harf;
            if (useRoundQueue && _roundQueue.Count > 0)
            {
                harf = _roundQueue.Dequeue();
            }
            else
            {
                harf = Random.value < 0.4f
                    ? sesli[Random.Range(0, sesli.Length)]
                    : sessiz[Random.Range(0, sessiz.Length)];
            }

            TMP_Text textComp = newLetter.GetComponentInChildren<TMP_Text>();
            if (textComp != null)
            {
                textComp.text = harf.ToString();
            }

            Rigidbody2D rb = newLetter.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0, -fallSpeed);
            }
        }
    }
}
