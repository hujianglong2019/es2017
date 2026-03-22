using UnityEngine;
using System.Collections;

public class UIScalePanel2 : MonoBehaviour
{
    public RectTransform _target;

    public int _heightStart;

    public int _heightEnd;

    private int _currentHeight;

    private bool _show;

    void Awake()
    {
        if (_show)
        {
            _currentHeight = _heightEnd;
        }
        else
        {
            _currentHeight = _heightStart;
        }
    }
    void OnEnable()
    {
        Vector2 startSize = _target.sizeDelta;
        _target.sizeDelta = new Vector2(startSize.x, _currentHeight);
    }
    public void OnSelected()
    {
        _show = !_show;

        if (_show)
        {
            _currentHeight = _heightEnd;
        }
        else
        {
            _currentHeight = _heightStart;
        }
    }
    public void ReSetPanel()
    {
        _show = true;
        OnSelected();
        Vector2 startSize = _target.sizeDelta;
        _target.sizeDelta = new Vector2(startSize.x, _currentHeight);
    }
    void Update()
    {
        Vector2 startSize = _target.sizeDelta;
        Vector2 newSize = Vector2.MoveTowards(startSize, new Vector2(startSize.x, _currentHeight), 50f);
        _target.sizeDelta = newSize;
    }
}
