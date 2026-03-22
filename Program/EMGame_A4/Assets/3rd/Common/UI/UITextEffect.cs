using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.EventSystems;

public class UITextEffect : MonoBehaviour {

    [HideInInspector]
    public string _textStr;

    protected string _currentText;
    protected Text _text;

    protected bool _isEnd;

    protected float _time1;
    protected float _time2;

    public bool IsEnd
    {
        get
        {
            return _isEnd;
        }
    }
    
    void Awake()
    {
        _text = GetComponent<Text>();
        _isEnd = false;
    }

    public void ShowTypingEffect(bool value = true,float time1 = 0.1f, float time2 = 0.1f)
    {
        _time1 = time1;
        _time2 = time2;
        _isEnd = false;
        StopAllCoroutines();
        if (value && gameObject.activeInHierarchy)
            StartCoroutine("TypingEffect");
        else
            _text.text = _textStr;
    }

    IEnumerator TypingEffect()
    {
        for (int i=1;i<=_textStr.Length;)
        {
            i += UnityEngine.Random.Range(1, 5);
            if(i> _textStr.Length)
            {
                i = _textStr.Length;
                _currentText = _textStr.Substring(0, i);
                _text.text = _currentText;
                _isEnd = true;
                yield break;
            }
            _currentText = _textStr.Substring(0, i);
            _text.text = _currentText + "_";
            yield return new WaitForSeconds(_time1);

            _currentText = _textStr.Substring(0, i);
            _text.text = _currentText;
            yield return new WaitForSeconds(_time2);
        }
    }
}
