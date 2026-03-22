using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

public class MyDOTween : MonoBehaviour
{
    public enum TweenType
    {
        AnchorPos,
        LocalScale,
        Fade,
        AnchorPos_UseStartPos,
    }

    public TweenType _type;

    public float _delay = 0;

    public float _tweenTime = 1;
    public int _loopTimes = -1;
    public LoopType _loopType = LoopType.Restart;

    public Ease _easeType = Ease.Linear;

#if UNITY_EDITOR
    [ShowIf("_type", TweenType.AnchorPos)]
#endif
    public Vector2 _anchorPos;
    private Vector2 _anchorPosStart;

#if UNITY_EDITOR
    [ShowIf("_type", TweenType.AnchorPos_UseStartPos)]
#endif
    public Vector2 _anchorPosStart_UseStartPos;

    [HideInInspector]
    public Vector2 _anchorPosEnd_UseStartPos;
  
#if UNITY_EDITOR
    [ShowIf("_type", TweenType.LocalScale)]
#endif
    public Vector3 _scale;
    private Vector3 _scaleStart;

#if UNITY_EDITOR
    [ShowIf("_type", TweenType.Fade)]
#endif
    public float _startAlpha;
    private float _targetAlpha;
   
    private CanvasGroup _canvasGroup;

    void Awake()
    {
        _anchorPosStart = GetComponent<RectTransform>().anchoredPosition;
        _anchorPosEnd_UseStartPos = GetComponent<RectTransform>().anchoredPosition;
        _scaleStart = transform.localScale;
        _canvasGroup = GetComponent<CanvasGroup>();
        if(_canvasGroup!=null)
            _targetAlpha = _canvasGroup.alpha ;
    }

    void OnEnable()
    {
        switch(_type)
        {
            case TweenType.AnchorPos:
                RectTransform anchorRect = GetComponent<RectTransform>();
                anchorRect.anchoredPosition = _anchorPosStart;
                anchorRect.DOAnchorPos(_anchorPos, _tweenTime).SetLoops(_loopTimes, _loopType).SetDelay(_delay).SetEase(_easeType);
                break;
            case TweenType.AnchorPos_UseStartPos:
                anchorRect = GetComponent<RectTransform>();
                anchorRect.anchoredPosition = _anchorPosStart_UseStartPos;
                anchorRect.DOAnchorPos(_anchorPosEnd_UseStartPos, _tweenTime).SetLoops(_loopTimes, _loopType).SetDelay(_delay).SetEase(_easeType);
                break;
            case TweenType.LocalScale:
                transform.localScale = _scaleStart;
                transform.DOScale(_scale, _tweenTime).SetLoops(_loopTimes, _loopType).SetDelay(_delay).SetEase(_easeType);
                break;
            case TweenType.Fade:
                if(_canvasGroup!=null)
                {
                    _canvasGroup.alpha = _startAlpha;
                    _canvasGroup.DOFade(_targetAlpha, _tweenTime).SetLoops(_loopTimes, _loopType).SetDelay(_delay).SetEase(_easeType);
                }
                break;
        }
    }
	
    void OnDisable()
    {
        GetComponent<RectTransform>().DOKill();
    }
}
