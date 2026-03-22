using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.EventSystems;
using XL.Game.Language;
using System.Text.RegularExpressions;

public class UIMoneyInputField :MonoBehaviour
{
    protected long _value;
    public long value
    {
        get { return _value; }

        set {
            _value = value;
            _inputFiledRead.text =  Utility.GetMoneyWithSymbol(_value,GameConst.CurrencyType(), false);
            _inputField.gameObject.SetActive(false);
        }
    }

    public InputField _inputField;
    public InputField _inputFiledRead;
    public long maxValue;
    public long minValue;

    private bool _readOnly;
    public bool ReadOnly
    {
        get { return _readOnly; }
        set {
            _readOnly = value;
            if(_readOnly)
            {
                _inputFiledRead.gameObject.SetActive(true);
                _inputField.gameObject.SetActive(false);
                _inputFiledRead.interactable = false;
                _inputField.interactable = false;
            }
            else
            {
                _inputFiledRead.gameObject.SetActive(true);
                _inputField.gameObject.SetActive(true);
                _inputFiledRead.interactable = true;
                _inputField.interactable = true;
            }
        }
    }

    void Awake()
    {
        _inputField.onValueChanged.AddListener(OnValueChanged);
        _inputField.onEndEdit.AddListener(OnEditEnd);
        //_inputField.onValidateInput += delegate (string input, int charIndex, char addedChar) { return OnValidateInput(addedChar); };
        maxValue = long.MaxValue;
        EventTriggerListener.Get(_inputFiledRead.gameObject).onDown = OnReadDown;
    }


    void OnReadDown(GameObject obj)
    {
        if (ReadOnly)
            return;

        _inputFiledRead.gameObject.SetActive(false);
        _inputField.gameObject.SetActive(true);
        //_inputField.Select();
        _inputField.text = Utility.GetMoneyWithoutSymbol(_value);
        _inputField.ActivateInputField();
        //UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(_inputField.gameObject,null);
        //_inputField.OnPointerClick(new PointerEventData(EventSystem.current));
    }

    char OnValidateInput(char addedChar)
    {
        if (!char.IsDigit(addedChar))
            addedChar = '\0';
        return addedChar;
    }

    void OnValueChanged(string text)
    {
        string d = Regex.Replace(text, @"[^\d]*", "");

        if(d=="")
        {
            d = "0";
        }

        long v = long.Parse(d);

        if (maxValue < v)
            v = maxValue;
        else if (minValue > v)
            v = minValue;

        _value = v;
        _inputField.text = Utility.GetMoneyWithoutSymbol(_value);

        _inputFiledRead.text = "";


    }

    void OnEditEnd(string text)
    {
        _inputFiledRead.gameObject.SetActive(true);
        //_inputField.Select();
        _inputField.ActivateInputField();
        _inputFiledRead.text = Utility.GetMoneyWithSymbol(_value,GameConst.CurrencyType(), false);
        _inputField.gameObject.SetActive(false);
    }

    /*public override void OnSelect(BaseEventData eventData)
    {
        text = Language.Instance.GetMoney(_value);
    }*/
}
