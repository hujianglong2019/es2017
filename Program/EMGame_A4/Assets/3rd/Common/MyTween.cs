using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;

public enum TweenType
{
    MoveTo,
    MoveFrom,
    ScaleTo,
    ScaleFrom,
    RotateTo,
    RotateFrom,
    ColorTo,
    ColorFrom,
}

public enum TweenStyle
{
    Time,
    Speed,
}

public class MyTween : MonoBehaviour
{
    public TweenType _tweenType = TweenType.MoveTo;
    public iTween.LoopType _loopType = iTween.LoopType.none;
    public iTween.EaseType _easeType = iTween.EaseType.linear;
    public AnimationCurve _curve = new AnimationCurve();
    public TweenStyle _tweenStyle = TweenStyle.Time;
    public Vector3 _vector3;
    public Color _color;
    public float _tweenTime;
    public float _tweenSpeed;
    public bool _islocal = false;
    public float _delayTime = 0;
    public int _loopTimes = 0;
    public bool _resetWhenDisable = true;

    [SerializeField]
    private UnityEvent _event;

    private UnityAction _action;

    private Vector3 _mPosition, _mScale, _mRotate;
    private Color _mColor;
    private int _curLoopTimes = 0;
    private bool _init = false;

    void Awake()
    {
        Init();
    }

    void Init()
    {
        if(!_init)
        {
            _init = true;

            _mPosition = transform.localPosition;
            _mScale = transform.localScale;
            _mRotate = transform.localRotation.eulerAngles;

            if (null != GetComponent<Graphic>())
                _mColor = GetComponent<Graphic>().color; //暂时只支持ugui组件颜色
        }
    }

    void TweenDelay()
    {
       switch (_tweenType)
        {
            case TweenType.MoveTo:

                if (_tweenStyle == TweenStyle.Speed)
                {
                    if (_easeType == iTween.EaseType.curve)
                    {
                        Debug.LogError("暂时只支持Time类型的Curve变化!");
                        return;
                    }
                    iTween.MoveTo(gameObject, iTween.Hash("position", _vector3, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                }
                else
                {
                    if (_easeType == iTween.EaseType.curve)
                    {
                        for (int i = 0; i < _curve.keys.Length; i++)
                        {
                            _curve.keys[i].time *= _tweenTime;
                        }
                    }

                    iTween.MoveTo(gameObject, iTween.Hash("position", _vector3, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                }
                break;
            case TweenType.MoveFrom:
                if (_tweenStyle == TweenStyle.Speed)
                    iTween.MoveFrom(gameObject, iTween.Hash("position", _vector3, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                else
                    iTween.MoveFrom(gameObject, iTween.Hash("position", _vector3, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                break;
            case TweenType.ScaleTo:
                if (_tweenStyle == TweenStyle.Speed)
                    iTween.ScaleTo(gameObject, iTween.Hash("scale", _vector3, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                else
                    iTween.ScaleTo(gameObject, iTween.Hash("scale", _vector3, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                break;
            case TweenType.ScaleFrom:
                if (_tweenStyle == TweenStyle.Speed)
                    iTween.ScaleFrom(gameObject, iTween.Hash("scale", _vector3, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                else
                    iTween.ScaleFrom(gameObject, iTween.Hash("scale", _vector3, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                break;
            case TweenType.RotateTo:
                if (_tweenStyle == TweenStyle.Speed)
                    iTween.RotateTo(gameObject, iTween.Hash("rotation", _vector3, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                else
                    iTween.RotateTo(gameObject, iTween.Hash("rotation", _vector3, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                break;
            case TweenType.RotateFrom:
                if (_tweenStyle == TweenStyle.Speed)
                    iTween.RotateFrom(gameObject, iTween.Hash("rotation", _vector3, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                else
                    iTween.RotateFrom(gameObject, iTween.Hash("rotation", _vector3, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime));
                break;
            case TweenType.ColorTo:
                if (_tweenStyle == TweenStyle.Speed)
                    iTween.ColorTo(gameObject, iTween.Hash("color", _color, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                else
                    iTween.ColorTo(gameObject, iTween.Hash("color", _color, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                break;
            case TweenType.ColorFrom:
                if (_tweenStyle == TweenStyle.Speed)
                    iTween.ColorFrom(gameObject, iTween.Hash("color", _color, "speed", _tweenSpeed, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                else
                    iTween.ColorFrom(gameObject, iTween.Hash("color", _color, "time", _tweenTime, "islocal", _islocal, "looptype", _loopType, "easetype", _easeType,
                        "oncomplete", "OnComplete", "oncompletetarget", gameObject, "delay", _delayTime, "animationCurve", _curve));
                break;
        }
    }

    public void Play()
    {
        OnDisable();
        OnEnable();
    }

    public void SetEnable(bool enable)
    {
        Init();
        enabled = enable;
        if(!enable)
        {
            DelayCallFunctionManager.Instance.StopDelayCallFunction(gameObject, TweenDelay);
            iTween.StopImmediate(gameObject);
        }
        else
        {
            Play();
        }
    }

    void OnEnable()
    {
        Init();
        iTween.StopImmediate(gameObject);
        _curLoopTimes = 0;
        DelayCallFunctionManager.Instance.StartDelayCallFunction(gameObject, TweenDelay, 0.01f);
    }

    void OnDisable()
    {
        Init();
        iTween.Stop(gameObject);
        if(_resetWhenDisable)
            ResetToDefault();
    }

    public void ResetToDefault()
    {
        transform.localPosition = _mPosition;
        transform.localScale = _mScale;
        transform.localRotation = Quaternion.Euler(_mRotate);

        if (null != GetComponent<Graphic>())
            GetComponent<Graphic>().color = _mColor; //暂时只支持ugui组件颜色
    }

    public void SetActionEvent(UnityAction action)
    {
        _action = action;
    }

    #region reset default 
    public void ResetDefaultColor(Color c)
    {
        _mColor = c;
    }

    public void ResetDefaultPosition(Vector3 pos)
    {
        _mPosition = pos;
    }

    public void ResetDefaultPScale(Vector3 scale)
    {
        _mScale = scale;
    }

    public void ResetDefaultRotation(Vector3 rotate)
    {
        _mRotate = rotate;
    }
    #endregion

    void OnComplete()
    {
        _curLoopTimes++;

        if(_loopTimes > 0 && _curLoopTimes >= _loopTimes)
        {
            iTween.Stop(gameObject);
        }

        if(_loopType == iTween.LoopType.none) 
        {
            if(null != _event)
                _event.Invoke();
            if (null != _action)
                _action();
        }
    }
}