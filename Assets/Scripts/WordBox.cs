using System.Globalization;
using TMPro;
using UnityEngine;

// Balonlardan toplanan harfleri tutar, kelime dolunca kendisi kontrol eder.
public class WordBox : MonoBehaviour
{
    public static WordBox instance;

    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private RoundManager roundManager;
    public GameManager gameManager;

    private static readonly CultureInfo tr = new CultureInfo("tr-TR");
    private string currentWord = "";

    void Awake()
    {
        instance = this;
    }

    public void AddLetter(string letter)
    {
        int targetLength = roundManager.CurrentTarget.Length;
        if (currentWord.Length >= targetLength) return; // kelime zaten dolu

        currentWord += letter;
        roundManager.ShowTyped(currentWord);

        // Son harf de gorunsun diye yarim saniye bekle, sonra kontrol et
        if (currentWord.Length == targetLength) Invoke(nameof(CheckWord), 0.5f);
    }

    public void RemoveLastLetter()
    {
        if (currentWord.Length == 0) return;

        CancelInvoke(nameof(CheckWord));
        currentWord = currentWord.Substring(0, currentWord.Length - 1);
        roundManager.ShowTyped(currentWord);
    }

    public void CheckWord()
    {
        bool correct = currentWord.ToLower(tr) == roundManager.CurrentTarget;
        currentWord = "";

        if (correct)
        {
            ShowFeedback("HARİKA!", Color.green);
            gameManager.AddScore(10);
            roundManager.OnCorrectWord();
        }
        else
        {
            ShowFeedback("TEKRAR DENE", Color.yellow);
            roundManager.ShowTyped(currentWord);
        }
    }

    void ShowFeedback(string message, Color color)
    {
        feedbackText.text = message;
        feedbackText.color = color;
        CancelInvoke(nameof(ClearFeedback));
        Invoke(nameof(ClearFeedback), 2f);
    }

    void ClearFeedback()
    {
        feedbackText.text = "";
    }
}