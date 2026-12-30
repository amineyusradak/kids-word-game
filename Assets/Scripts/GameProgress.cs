using UnityEngine;

public static class GameProgress
{
    private const string Key = "bolum";
    private const int SectionsPerWorld = 10;

    private static readonly string[] worldNames = { "Deniz Altı", "Çiçek Bahçesi", "Şeker Diyarı", "Uzay" };

    // Kayitli bolum. Kayit yoksa 1.
    public static int Current => PlayerPrefs.GetInt(Key, 1);

    // 1-10 arasi: bu dunyanin kacinci bolumu
    public static int Section => (Current - 1) % SectionsPerWorld + 1;

    public static string WorldName
    {
        get
        {
            int world = (Current - 1) / SectionsPerWorld;
            return worldNames[Mathf.Min(world, worldNames.Length - 1)];
        }
    }

    public static void CompleteSection()
    {
        PlayerPrefs.SetInt(Key, Current + 1);
        PlayerPrefs.Save();
    }
}