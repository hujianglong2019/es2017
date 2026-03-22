using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class EMMobaWarChessPopText : MonoBehaviour
{
    public RectTransform _rect;
    public Vector3 _offset = new Vector3(0, 100, 0);

    public TextMeshProUGUI _text;
    private Vector3 _worldPosition;

    public Vector3 WorldPosition
    {
        get
        {
            return _worldPosition - _offset;
        }
    }

    public void Reset()
    {
        DOTween.Kill(_text);
    }

    public void Show(string text,Vector3 position,float time, float delayIndex)
    {
        _text.text = text;
        _worldPosition = position + _offset;
        _text.GetComponent<CanvasGroup>().alpha = 0;
        Tweener tweener = _text.GetComponent<CanvasGroup>().DOFade(1, time / 2).SetLoops(2, LoopType.Yoyo).SetDelay(0.2f + 0.35f * delayIndex);
        tweener.OnComplete(delegate { this.gameObject.SetActive(false); });

        RectTransform textRect = _text.GetComponent<RectTransform>();
        textRect.anchoredPosition = Vector2.zero;
        tweener = textRect.DOAnchorPos3D(new Vector3(textRect.anchoredPosition.x, textRect.anchoredPosition.y + 60, 0), time, true).SetDelay(0.2f + 0.35f * delayIndex);

        Update();
    }

    private void Update()
    {
        Vector3 screenPosition = EMMobaWarChessManager.Instance._render._gameCamera.WorldToScreenPoint(_worldPosition);
        _rect.anchoredPosition = ScreenPointToUIPoint(this.GetComponentInParent<Canvas>(), screenPosition);
    }

    Vector2 ScreenPointToUIPoint(Canvas canvas, Vector3 ScreenPoint)
    {
        Vector2 v_new;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(this.transform.parent.GetComponent<RectTransform>(), ScreenPoint, canvas.worldCamera, out v_new);
        return v_new;
    }
}
