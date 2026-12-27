using DG.Tweening;
using UnityEngine;

public class FloatUpDown : MonoBehaviour
{
    [SerializeField] private float distance = 40f;
    [SerializeField] private float duration = 1.5f;

    void Start()
    {
        RectTransform rect = GetComponent<RectTransform>();

        rect.DOAnchorPosY(rect.anchoredPosition.y + distance, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }
}