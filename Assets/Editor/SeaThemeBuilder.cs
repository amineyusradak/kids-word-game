using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Iki ekrani ve harf prefab'ini deniz tarzina giydirir.
// Ayni menuye tekrar basmak sorun cikarmaz.
public static class SeaThemeBuilder
{
    const string World = "Assets/Resources/Dunyalar/Deniz/";
    const string Ui = "Assets/Art/Arayuz/";
    const string OutlinePath = Ui + "YaziKonturlu.mat";

    // Balon govdesinin merkezi, resmin ortasindan bu kadar yukarida (resim yuksekliginin orani)
    const float BodyOffset = 0.1875f;

    static readonly Color Navy = new Color32(10, 70, 120, 255);

    [MenuItem("Kelime Oyunu/Deniz Tarzini Uygula")]
    static void ApplyFromMenu()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Uygulanmadi", "Once Play'i durdur.", "Tamam");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Apply();
        EditorUtility.DisplayDialog("Hazir", "Deniz tarzi iki ekrana da uygulandi.", "Tamam");
    }

    public static void Apply()
    {
        ImportSprites();
        Material outline = GetOutlineMaterial();

        StyleGame(outline);
        StyleLetterPrefab();
        StyleMenu(outline);
        AssetDatabase.SaveAssets();
    }

    // ---------- ACILIS EKRANI ----------
    static void StyleMenu(Material outline)
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        Transform canvas = FindCanvas();

        SetBackground(canvas.Find("Background"));
        AddSeaLife(canvas);

        MenuBalloon(canvas, "Balloon1", "A", "Kirmizi", -310, 60, 1.9f);
        MenuBalloon(canvas, "Balloon2", "C", "Mavi", 310, 40, 2.3f);
        MenuBalloon(canvas, "Balloon3", "B", "Turuncu", 0, 170, 2.1f);

        var title = canvas.Find("TitleText").GetComponent<TMP_Text>();
        Place(title.rectTransform, 0, 640, 760, 320); // oyunun adi: yazi Inspector'dan degisir
        Style(title, 135, Color.white, TextAlignmentOptions.Center);
        title.fontSharedMaterial = outline;
        title.lineSpacing = -20;

        var play = canvas.Find("PlayButton").GetComponent<Image>();
        SetSprite(play, Ui + "OynaDugmesi.png", Color.white);
        play.raycastPadding = Vector4.zero;
        Place(play.rectTransform, 0, -430, 560, 230);
        var label = play.GetComponentInChildren<TMP_Text>();
        Place(label.rectTransform, 0, 11, 480, 170);
        Style(label, 110, Color.white, TextAlignmentOptions.Center);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void MenuBalloon(Transform canvas, string name, string letter, string sprite, float x, float y, float duration)
    {
        Image image = GetOrAddImage(canvas, name);
        SetSprite(image, World + "Balonlar/" + sprite + ".png", Color.white);
        image.raycastTarget = false;
        Place(image.rectTransform, x, y, 240, 400);

        var old = image.GetComponent<FloatUpDown>();
        if (old) Object.DestroyImmediate(old);
        Move(image.gameObject, 0, 35, 5, duration);

        Transform child = image.transform.Find("Harf");
        TMP_Text text = child
            ? child.GetComponent<TMP_Text>()
            : NewRect(image.transform, "Harf").gameObject.AddComponent<TextMeshProUGUI>();
        text.text = letter;
        text.raycastTarget = false;
        Place(text.rectTransform, 0, BodyOffset * 400, 180, 180);
        Style(text, 120, Color.white, TextAlignmentOptions.Center);
    }

    // ---------- DENIZ CANLILARI (iki ekranda ayni) ----------
    static void AddSeaLife(Transform canvas)
    {
        foreach (string name in new[] { "Fish1", "Fish2" })
        {
            Transform old = canvas.Find(name);
            if (old) Object.DestroyImmediate(old.gameObject);
        }

        Transform background = canvas.GetChild(0);
        Transform sea = background.Find("SeaLife");
        if (sea) Object.DestroyImmediate(sea.gameObject);

        // Ayri Canvas: canlilar hareket edince ekranin geri kalani yeniden cizilmez
        RectTransform root = NewRect(background, "SeaLife");
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.sizeDelta = Vector2.zero;
        root.gameObject.AddComponent<Canvas>();

        //     resim           x      y      gen  yuk  yon  yuz  bob tilt sure
        Creature(root, "Yosun1",       0.06f, 0.15f, 110, 420, 1, 0, 0, 5, 2.6f);
        Creature(root, "Yosun2",       0.14f, 0.15f, 110, 320, -1, 0, 0, 6, 2.1f);
        Creature(root, "Yosun1",       0.94f, 0.15f, 110, 440, -1, 0, 0, 5, 2.4f);
        Creature(root, "Yosun2",       0.86f, 0.15f, 110, 330, 1, 0, 0, 6, 2.9f);
        Creature(root, "Balik1",       0.14f, 0.43f, 150, 87, 1, 620, 18, 0, 2.6f);
        Creature(root, "Balik2",       0.88f, 0.36f, 135, 78, -1, 560, 22, 0, 3.1f);
        Creature(root, "Balik3",       0.20f, 0.27f, 120, 69, 1, 480, 14, 0, 2.2f);
        Creature(root, "Kaplumbaga",   0.80f, 0.66f, 190, 122, -1, 500, 20, 3, 5f);
        Creature(root, "Denizanasi",   0.12f, 0.60f, 125, 180, 1, 0, 70, 4, 3.4f);
    }

    static void Creature(Transform sea, string sprite, float x, float y, float w, float h, int direction,
        float swim, float bob, float tilt, float duration)
    {
        Image image = NewRect(sea, sprite).gameObject.AddComponent<Image>();
        SetSprite(image, World + sprite + ".png", Color.white);
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(x, y);
        rect.pivot = sprite.StartsWith("Yosun") ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(w, h);
        rect.localScale = new Vector3(direction, 1, 1);
        Move(image.gameObject, swim, bob, tilt, duration);
    }

    static void Move(GameObject go, float swim, float bob, float tilt, float duration)
    {
        var move = go.GetComponent<GentleMove>();
        if (!move) move = go.AddComponent<GentleMove>();
        var so = new SerializedObject(move);
        so.FindProperty("swim").floatValue = swim;
        so.FindProperty("bob").floatValue = bob;
        so.FindProperty("tilt").floatValue = tilt;
        so.FindProperty("duration").floatValue = duration;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- OYUN EKRANI ----------
    static void StyleGame(Material outline)
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Transform canvas = FindCanvas();

        SetBackground(canvas.Find("Image"));
        AddSeaLife(canvas);

        // Dusen balonlar da ayri Canvas'ta: telefonda daha az is
        Transform letters = canvas.Find("LetterParent");
        if (!letters.GetComponent<Canvas>()) letters.gameObject.AddComponent<Canvas>();
        if (!letters.GetComponent<GraphicRaycaster>()) letters.gameObject.AddComponent<GraphicRaycaster>();

        AddCard(canvas, "TimerCard", 1, -380, 862, 290, 130);
        AddCard(canvas, "ScoreCard", 2, -75, 862, 290, 130);
        AddCard(canvas, "HintCard", 3, 0, 610, 1000, 270);

        // Sure ve puan
        var game = Object.FindAnyObjectByType<GameManager>();
        CardText(game.timerText, -380, 866, 240, 90, 52);
        CardText(game.scoreText, -75, 866, 240, 90, 52);

        // Resim ve ipucu
        var round = new SerializedObject(Object.FindAnyObjectByType<RoundManager>());
        var picture = (Image)round.FindProperty("wordImage").objectReferenceValue;
        var hint = (TMP_Text)round.FindProperty("hintText").objectReferenceValue;
        picture.name = "WordImage";
        picture.preserveAspect = true;
        picture.raycastTarget = false;
        Place(picture.rectTransform, -350, 616, 205, 205);
        CardText(hint, 120, 616, 680, 170, 120);

        // Kabarciklarin basladigi ve patladigi yer
        var spawn = (RectTransform)canvas.Find("SpawnArea");
        spawn.anchoredPosition = new Vector2(0, 380);
        var line = (RectTransform)canvas.Find("FinishLineImage");
        line.anchoredPosition = new Vector2(0, -540);
        line.sizeDelta = new Vector2(0, 60);
        line.GetComponent<Image>().enabled = false; // yeri duruyor, resmi gorunmuyor
        foreach (Transform flag in line) flag.gameObject.SetActive(false);

        var feedback = canvas.Find("FeedbackText").GetComponent<TMP_Text>();
        Place(feedback.rectTransform, 0, -610, 1000, 110);
        Style(feedback, 72, feedback.color, TextAlignmentOptions.Center);
        feedback.fontSharedMaterial = outline;
        feedback.raycastTarget = false;

        // Kelime kutusu ve dugmeler
        var box = canvas.Find("WordBox").GetComponent<Image>();
        SetSprite(box, World + "Kart.png", Color.white);
        box.type = Image.Type.Sliced;
        Place(box.rectTransform, 0, -780, 620, 190);
        CardText(box.transform.Find("WordBoxText").GetComponent<TMP_Text>(), 0, 5, 540, 140, 110);
        PlaceButton(box.transform.Find("DeleteButton"), "DugmeSil", -420, 0, 190);
        PlaceButton(box.transform.Find("ConfirmButton"), "DugmeOnay", 420, 0, 190);

        // Ust dugmeler
        PlaceButton(canvas.Find("MenuButton"), "DugmeAyar", 435, 862, 140);
        var sound = Object.FindAnyObjectByType<SoundToggleButton>();
        sound.soundOnIcon = Load(Ui + "DugmeSes.png");
        sound.soundOffIcon = Load(Ui + "DugmeSesKapali.png");
        PlaceButton(sound.iconImage.transform, "DugmeSes", 270, 862, 140);
        EditorUtility.SetDirty(sound);

        StyleSettings(canvas);

        // Sure bitince cikan yazi
        Transform over = canvas.Find("GameOverPanel");
        over.GetComponent<Image>().color = new Color32(8, 45, 85, 190);
        var overText = over.GetComponentInChildren<TMP_Text>(true);
        Place(overText.rectTransform, 0, 0, 1000, 400);
        Style(overText, 170, Color.white, TextAlignmentOptions.Center);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void StyleSettings(Transform canvas)
    {
        Transform panel = canvas.Find("MenuPanel");
        panel.GetComponent<Image>().color = new Color32(8, 45, 85, 120);
        panel.Find("BlurPanel").GetComponent<Image>().color = new Color32(8, 45, 85, 120);
        AddCard(panel, "SettingsCard", 1, 0, 60, 860, 1000);

        PlaceButton(panel.Find("closeButton"), "DugmeKapat", 370, 510, 150);
        SettingsRow(panel, "RestartButton", "DugmeTekrar", 340);
        SettingsRow(panel, "PauseButton", "DugmeDuraklat", 60);
        SettingsRow(panel, "SoundToggleButton", "DugmeSes", -220);

        var slider = (RectTransform)panel.Find("SoundToggleButton/Slider");
        slider.anchoredPosition = new Vector2(420, 0);
        slider.sizeDelta = new Vector2(260, 50);
    }

    static void SettingsRow(Transform panel, string name, string sprite, float y)
    {
        Transform button = panel.Find(name);
        PlaceButton(button, sprite, -270, y, 180);

        var text = button.Find("Text (TMP)").GetComponent<TMP_Text>();
        text.raycastTarget = false;
        bool hasSlider = button.Find("Slider");
        Place(text.rectTransform, hasSlider ? 200 : 370, 5, hasSlider ? 160 : 500, 110);
        Style(text, 58, Navy, TextAlignmentOptions.Left);
        text.textWrappingMode = TextWrappingModes.NoWrap;
    }

    // ---------- HARF PREFAB'I ----------
    static void StyleLetterPrefab()
    {
        const string path = "Assets/LetterPrefab.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);

        var image = root.transform.Find("BalloonBackground").GetComponent<Image>();
        SetSprite(image, World + "Balonlar/Kirmizi.png", Color.white); // renk oyunda rastgele secilir
        Place(image.rectTransform, 0, 0, 204, 340);
        image.rectTransform.pivot = new Vector2(0.5f, 0.5f + BodyOffset); // govdenin ortasindan sallansin
        image.rectTransform.anchoredPosition = Vector2.zero;
        Move(image.gameObject, 0, 0, 7, 1.3f);

        var text = root.transform.Find("Text (TMP)").GetComponent<TMP_Text>();
        Place(text.rectTransform, 0, 0, 170, 170);
        Style(text, 100, Color.white, TextAlignmentOptions.Center);
        text.raycastTarget = false;

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    // ---------- YARDIMCILAR ----------
    static Transform FindCanvas()
    {
        foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            var canvas = go.GetComponentInChildren<Canvas>();
            if (canvas) return canvas.transform;
        }
        throw new System.InvalidOperationException("Sahnede Canvas yok.");
    }

    static void SetBackground(Transform target)
    {
        var image = target.GetComponent<Image>();
        SetSprite(image, World + "ArkaPlan.png", Color.white);
        image.raycastTarget = false;

        // Her ekran boyutunu bosluk birakmadan kaplar
        var fitter = image.GetComponent<AspectRatioFitter>();
        if (!fitter) fitter = image.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectRatio = 1080f / 1920f;
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        target.SetAsFirstSibling();
    }

    static void AddCard(Transform parent, string name, int index, float x, float y, float w, float h)
    {
        Image image = GetOrAddImage(parent, name);
        SetSprite(image, World + "Kart.png", Color.white);
        image.type = Image.Type.Sliced;
        image.raycastTarget = false;
        Place(image.rectTransform, x, y, w, h);
        image.transform.SetSiblingIndex(index);
    }

    static void PlaceButton(Transform target, string sprite, float x, float y, float size)
    {
        var image = target.GetComponent<Image>();
        SetSprite(image, Ui + sprite + ".png", Color.white);
        Place(image.rectTransform, x, y, size, size);
    }

    static void CardText(TMP_Text text, float x, float y, float w, float h, float size)
    {
        Place(text.rectTransform, x, y, w, h);
        Style(text, size, Navy, TextAlignmentOptions.Center);
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
    }

    static void Style(TMP_Text text, float size, Color color, TextAlignmentOptions alignment)
    {
        text.enableAutoSizing = true; // sigmazsa kendiliginden kuculur
        text.fontSizeMax = size;
        text.fontSizeMin = 20;
        text.fontStyle = FontStyles.Bold;
        text.color = color;
        text.alignment = alignment;
        EditorUtility.SetDirty(text);
    }

    static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
        EditorUtility.SetDirty(rect);
    }

    static RectTransform NewRect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static Image GetOrAddImage(Transform parent, string name)
    {
        Transform old = parent.Find(name);
        return old ? old.GetComponent<Image>() : NewRect(parent, name).gameObject.AddComponent<Image>();
    }

    static void SetSprite(Image image, string path, Color color)
    {
        image.sprite = Load(path);
        image.color = color;
        image.type = Image.Type.Simple;
        EditorUtility.SetDirty(image);
    }

    static Sprite Load(string path)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (!sprite) throw new System.IO.FileNotFoundException("Resim bulunamadi: " + path);
        return sprite;
    }

    static void ImportSprites()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { World.TrimEnd('/'), Ui.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spriteBorder = path.EndsWith("Kart.png") ? new Vector4(72, 72, 72, 72) : Vector4.zero;
            importer.SaveAndReimport();
        }
    }

    static Material GetOutlineMaterial()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(OutlinePath);
        if (material) return material;

        material = new Material(TMP_Settings.defaultFontAsset.material);
        material.EnableKeyword("OUTLINE_ON");
        material.SetColor("_OutlineColor", Navy);
        material.SetFloat("_OutlineWidth", 0.22f);
        material.SetFloat("_FaceDilate", 0.18f);
        AssetDatabase.CreateAsset(material, OutlinePath);
        return material;
    }
}
