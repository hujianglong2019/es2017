using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TextMissEffect : MonoBehaviour
{
    public float _destoryTime =2f;
    protected float _currentTime;
    protected Text _text;
    protected Color _textColor;
    protected Color _currentTextColor;
    protected Vector2 _pos;

    protected bool _bShow;
    protected bool _bColor;

    void Awake()
    {
        _text = this.GetComponent<Text>();
        _textColor = _text.color;
    }

    void OnEnable()
    {
        _bShow = false;
    }

    void Update()
    {
        if(_bShow)
        {
            if (_currentTime <= 0)
            {
                Destroy(this.gameObject);
                return;
            }
            _currentTime -= Time.deltaTime;
            _pos.y += Time.deltaTime*40;
            this.GetComponent<RectTransform>().anchoredPosition = _pos;

            Color color = _text.color;

            if (_bColor)
            {
                color.a += Time.deltaTime*2 ;
            }

            if (color.a >= 1 || !_bColor)
            {
                _bColor = false;
                color.a -= Time.deltaTime*4;
            }

            _text.color = color;

        }
       
    }

    public void Show()
    {
        _text.color = new Color(_textColor.r, _textColor.g, _textColor.b, 0);
        _pos = this.GetComponent<RectTransform>().anchoredPosition;
        _currentTime = _destoryTime;
        _bShow = true;
        _bColor = true;
    }
}
