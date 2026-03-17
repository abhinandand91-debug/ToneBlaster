using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class NoteUIItem : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    public void Initialize(string noteName, float duration)
    {
        text.text = noteName + " (" + duration.ToString("F1") + "s)";
        PlayAnimation();
    }

    private void PlayAnimation()
    {
        RectTransform rect = transform as RectTransform;

        rect.localScale = Vector3.zero;

        rect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        CanvasGroup cg = gameObject.GetComponent<CanvasGroup>();

        if (cg == null)
        {
            cg = gameObject.AddComponent<CanvasGroup>();
        }

        cg.alpha = 1f;

        cg.DOFade(0f, 1.5f).SetDelay(1f);

        rect.DOAnchorPosY(rect.anchoredPosition.y + 100f, 1.5f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                Destroy(gameObject);
            });
    }
}
