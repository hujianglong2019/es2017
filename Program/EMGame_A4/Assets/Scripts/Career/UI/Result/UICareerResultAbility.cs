using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerResultAbility : MonoBehaviour
{
    public Text _progressText;
    public RectTransform _progress;
    public float _progressMax = 381.9f;
    public Transform _frontItem, _backItem;
    public Text _title;
    public Image[] _bg;
    public Color[] _colors;
    private Tweener _hideTween;

    private float _startValue;
    private float _endValue;
    private float _currentValue;
    protected EMCareerCharacter _character;
    protected int _max;
    protected List<Transform> _frontItems, _backItems;
    private Action _callback;


    void Awake()
    {
        _frontItem.gameObject.SetActive(false);
        _backItem.gameObject.SetActive(false);

        _frontItems = new List<Transform>();
        _backItems = new List<Transform>();
    }

    public int GetAvaliableCharacterAbility(int value)
    {
        for (int i = EMCareerRole.CHARACTER_ABILITY_KEY.Length - 1; i >= 0; i--)
        {
            if (value > EMCareerRole.CHARACTER_ABILITY_KEY[i])
            {
                value -= EMCareerRole.CHARACTER_ABILITY_KEY[i];
                break;
            }
        }
        return value;
    }

    public int GetCurrentMaxCharacterAbility(int value)
    {
        int min = 0;
        int max = EMCareerRole.CHARACTER_ABILITY_KEY[0];
        for (int i = EMCareerRole.CHARACTER_ABILITY_KEY.Length - 1; i >= 0; i--)
        {
            if (value > EMCareerRole.CHARACTER_ABILITY_KEY[i])
            {
                min = EMCareerRole.CHARACTER_ABILITY_KEY[i];
                if (i < EMCareerRole.CHARACTER_ABILITY_KEY.Length - 1)
                    max = EMCareerRole.CHARACTER_ABILITY_KEY[i + 1];
                break;
            }
        }
        return max - min;
    }

    public int GetCharacterAbilityLevel(int value)
    {
        for (int i = EMCareerRole.CHARACTER_ABILITY_KEY.Length - 2; i >= 0 ; i--)
        {
            if (value >= EMCareerRole.CHARACTER_ABILITY_KEY[i])
                return i + 1;
        }
        return 0;
    }

    public void Show(EMCareerCharacter ability, float value, Action callback)
    {
        _callback = callback;
        _character = ability;
        _max = GameManager.Instance._careerGame._player.GetCharacterAbilityMaxLevel(ability);
        _startValue =  GameManager.Instance._careerGame._player._characterAbility[(int)ability];
        _endValue = _startValue + value;
        _currentValue = _startValue;

        for(int i=0;i< _bg.Length;i++)
        {
            _bg[i].color = _colors[(int)ability];
        }
        _title.text = LanguageManager.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY." + ability.ToString().ToUpper());

        Utility.SetActive(this.gameObject, true);
        this.GetComponent<CanvasGroup>().alpha = 1;
        _hideTween = this.GetComponent<CanvasGroup>().DOFade(0, 0.5F).SetDelay(1F).OnComplete(
            delegate {
                Utility.SetActive(this.gameObject, false);
                Utility.SetActive(this.transform.parent.gameObject, false);
                if (_callback != null)
                    _callback();
            }
            );
        _hideTween.Pause();
    }

    void Show(int ability, int expCurrent, int expMax)
    {
        _progressText.text = expCurrent + "/" + expMax;
        _progress.sizeDelta = new Vector2((float)expCurrent / expMax * _progressMax, _progress.sizeDelta.y);

        for (int i = 0; i < _max; i++)
        {
            if (i >= _frontItems.Count)
            {
                Transform front = Instantiate(_frontItem);
                System.Array.Resize(ref _bg, _bg.Length + 1);
                _bg[_bg.Length - 1] = front.GetComponent<Image>();
                Utility.SetParent(front, _frontItem.parent);
                _frontItems.Add(front);
                Transform back = Instantiate(_backItem);
                Utility.SetParent(back, _backItem.parent);
                _backItems.Add(back);
            }

            Utility.SetActive(_backItems[i].gameObject, true);
            Utility.SetActive(_frontItems[i].gameObject, i < ability);
        }

        for (int i = _max; i < _frontItems.Count; i++)
        {
            Utility.SetActive(_backItems[i].gameObject, false);
            Utility.SetActive(_frontItems[i].gameObject, false);
        }
    }

    private void FixedUpdate()
    {
        float speed = (_endValue - _startValue) / 2F;
        _currentValue += Time.fixedDeltaTime * speed;
        if (_currentValue > _endValue)
            _currentValue = _endValue;

        Show(GetCharacterAbilityLevel((int)_currentValue), GetAvaliableCharacterAbility((int)_currentValue), GetCurrentMaxCharacterAbility((int)_currentValue));

        if (_currentValue == _endValue && !_hideTween.IsPlaying())
            _hideTween.Play();
    }
}
