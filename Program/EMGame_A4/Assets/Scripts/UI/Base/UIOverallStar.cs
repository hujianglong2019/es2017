using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIOverallStar : MonoBehaviour
{
    public Image _star;
    public Image _bgStar;
    public RectTransform _bgMaskRect;
    public RectTransform _frontMaskRect;

    public bool _forceCenter = false;

    protected List<Image> _stars;
    protected List<Image> _bgStars;
    protected bool _bInit = false;

    private RectTransform _transform;
    public Vector2 _defaultPos;

    public bool _showHint = true;
    public bool _singleHint = false;
    private UIHintCustom _hint;

    void Awake()
    {
        Init();
    }
    
    void Init()
    {
        if (!_bInit)
        {
            if(null == _frontMaskRect)
            {
                _frontMaskRect = transform.Find("bg").GetComponent<RectTransform>();
                _frontMaskRect.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                _frontMaskRect.gameObject.AddComponent<Image>();
            }

            _stars = new List<Image>();
            _stars.Add(_star);
            _bgStars = new List<Image>();
            _bgStars.Add(_bgStar);
            _bInit = true;

            _transform = GetComponent<RectTransform>();
            if(_defaultPos == Vector2.zero)
                _defaultPos = _transform.anchoredPosition;
        }
    }

    public void Show(float back,float front, int total = 5)
    {
        Init();

        if (_showHint)
        {
            if (null == _hint)
            {
                _hint = GetComponent<UIHintCustom>();
                if (null == _hint)
                {
                    _hint = gameObject.AddComponent<UIHintCustom>();
                }
            }

            if (_singleHint || back == 0 || front == 0)
            {
                float star = total * (front == 0 ? back : front);
                if (star > total) star = total;
                _hint._content = string.Format(Language.Instance.GetText("STRINGS.CONFIG.PLAYER.STAR1"), (star).ToString("f2"));
            }
            else
            {
                float frontStar = total * front;
                float backStar = total * back;
                if (frontStar > total) frontStar = total;
                if (backStar > total) backStar = total;
                if (frontStar > backStar) frontStar = backStar;
                _hint._content = string.Format(Language.Instance.GetText("STRINGS.CONFIG.PLAYER.STAR2"), (frontStar).ToString("f2"), (backStar).ToString("f2"));
            }
        }

        if (back > 1) back = 1;
        if (front > 1) front = 1;

        for (int i=_bgStars.Count-1;i< total; i++)
        {
            Image s = GameObject.Instantiate(_star);
            s.transform.SetParent(_star.transform.parent);
            s.transform.transform.localPosition = Vector3.zero;
            s.transform.localScale = Vector3.one;
            float w = _stars[_stars.Count - 1].GetComponent<RectTransform>().sizeDelta.x;
            s.GetComponent<RectTransform>().anchoredPosition = _stars[_stars.Count - 1].GetComponent<RectTransform>().anchoredPosition + new  Vector2(w,0);
            _stars.Add(s);

            Image b = GameObject.Instantiate(_bgStar);
            b.transform.SetParent(_bgStar.transform.parent);
            b.transform.transform.localPosition = Vector3.zero;
            b.transform.localScale = Vector3.one;
            w = _bgStars[_bgStars.Count - 1].GetComponent<RectTransform>().sizeDelta.x;
            b.GetComponent<RectTransform>().anchoredPosition = _bgStars[_bgStars.Count - 1].GetComponent<RectTransform>().anchoredPosition + new Vector2(w, 0);
            _bgStars.Add(b);
        }

        for(int i=0;i< _bgStars.Count;i++)
        {
            if(i>= total)
            {
                _bgStars[i].gameObject.SetActive(false);
                _stars[i].gameObject.SetActive(false);
            }
            else
            {
                _bgStars[i].gameObject.SetActive(true);
                _stars[i].gameObject.SetActive(true);
            }
        }

        RectTransform rect = _stars[_stars.Count - 1].GetComponent<RectTransform>();
        float x = rect.sizeDelta.x;
        float y = rect.sizeDelta.y;

        Vector2 overSize;
        if (front != 0)
        {
            float width = front * total * 2;
            overSize = new Vector2(x * width / 2, y);
        }
        else
            overSize = new Vector2(0, y);
        _bgMaskRect.sizeDelta = overSize;

        if (back != 0)
        {
            float width = back * total * 2;
            overSize = new Vector2(x * width / 2, y);
        }
        else
            overSize = new Vector2(0, y);
        _frontMaskRect.sizeDelta = overSize;

        if(_forceCenter)
        {
            _transform.anchoredPosition = _defaultPos + new Vector2(2.5f * (1 - back) * x * _transform.localScale.x, 0);  
        }
    }
}
