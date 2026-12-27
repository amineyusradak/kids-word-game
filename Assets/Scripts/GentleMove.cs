using DG.Tweening;
using UnityEngine;

// Eklendigi nesneyi hafifce canlandirir. Degerler Inspector'dan ayarlanir, 0 = o hareket yok.
public class GentleMove : MonoBehaviour
{
    [SerializeField] private float swim = 0f;      // saga sola yuzme mesafesi
    [SerializeField] private float bob = 0f;       // yukari asagi mesafesi
    [SerializeField] private float tilt = 0f;      // sallanma acisi
    [SerializeField] private float duration = 2f;  // bir hareketin suresi (saniye)

    void Start()
    {
        var rect = (RectTransform)transform;

        if (swim != 0f)
            Loop(rect.DOAnchorPosX(swim * Mathf.Sign(rect.localScale.x), duration * 4f).SetRelative())
                .OnStepComplete(TurnAround);

        if (bob != 0f)
            Loop(rect.DOAnchorPosY(bob, duration).SetRelative());

        if (tilt != 0f)
        {
            rect.localEulerAngles = new Vector3(0, 0, -tilt);
            Loop(rect.DOLocalRotate(new Vector3(0, 0, tilt), duration));
        }
    }

    // Git-gel, sonsuza kadar; nesne silinince hareket de biter
    Tween Loop(Tween tween)
    {
        return tween.SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    void TurnAround()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
