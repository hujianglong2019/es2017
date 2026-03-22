using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MobaUIProgress : MonoBehaviour
{
    //public Slider _progressSlider;
    public UIScrollBar _progressSlider;
    public Text _progressTime;
    public RectTransform _fillRect;
    public GameObject _cover;

    [Header("拖动进度时触发录像变更的最小Tick差")]
    public int _minTicksToChange = 12;

    private bool _sliderChange;
    private float _totalTickCount;
    private int _perTickTime, _modifyTickCount;

    void Awake()
    {
        _progressSlider.RegisterPointerDownEvent(OnHandleDrag);
        _progressSlider.RegisterBeginDragEvent(OnHandleDrag);
        _progressSlider.RegisterDragEvent(OnHandleDrag);
        _progressSlider.RegisterEndDragEvent(OnHandleDragEnd);

        _progressSlider.onValueChanged.AddListener(OnSliderValueChange);
        _progressSlider.value = 0;

        _sliderChange = true;
    }

    void Update()
    {
        if (!_sliderChange || !MobaGame.Instance._bPlay)
            return;

        if (_totalTickCount <= 0)
        {
            _totalTickCount = (float)MobaGame.Instance.GetRecordVideoTickCount();
            _perTickTime = MobaGame.Instance.PerTickTime;
        }

        int t = MobaGame.Instance.TickCount * _perTickTime;
        int m = t / 60;
        int s = t % 60;
        _progressTime.text = string.Format("{0:D2}:{1:D2}", m, s);

        _progressSlider.value = MobaGame.Instance.TickCount / _totalTickCount;
    }

    void OnSliderValueChange(float value)
    {
        _fillRect.localScale = new Vector3(value, 1, 1);
    }

    void OnHandleDrag()
    {
        _sliderChange = false;

        _modifyTickCount = (int)(_totalTickCount * _progressSlider.value);
        int t = _modifyTickCount * MobaGame.Instance.PerTickTime;
        int m = t / 60;
        int s = t % 60;
        _progressTime.text = string.Format("{0:D2}:{1:D2}", m, s);
    }

    void OnHandleDragEnd()
    {
        int deltaTicks = _modifyTickCount - MobaGame.Instance.TickCount;

        if (deltaTicks > _minTicksToChange) //需要快进录像到后面时间点
        {
            _cover.SetActive(true);
            MobaGame.Instance.FastForward(_modifyTickCount, () => { _sliderChange = true; _cover.SetActive(false); });
        }
        else if (deltaTicks < -_minTicksToChange) //需要重播录像到前面的时间点
        {
            _cover.SetActive(true);
            MobaGame.Instance.FastReverse(_modifyTickCount, () => { _sliderChange = true; _cover.SetActive(false); });
        }
        else //没有触发录像进度变更
        {
            _sliderChange = true;
        }
    }
}
