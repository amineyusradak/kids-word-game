using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Dusen balon: rastgele renk secer ve asagi suzulur. Sallanma GentleMove'dan gelir.
public class BalloonAnimator : MonoBehaviour
{
    public float fallTime = 10f;

    // static: resimler bir kez yuklenir, butun balonlar ortak kullanir
    private static Sprite[] balloons;

    void Awake()
    {
        if (balloons == null) balloons = Resources.LoadAll<Sprite>("Dunyalar/Deniz/Balonlar");

        Image image = transform.Find("BalloonBackground").GetComponent<Image>();
        image.sprite = balloons[Random.Range(0, balloons.Length)];
    }

    void Start()
    {
        ((RectTransform)transform).DOAnchorPosY(-1400f, fallTime) // her telefonda ayni hiz
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject)
            .OnComplete(() => Destroy(gameObject));
    }
}
