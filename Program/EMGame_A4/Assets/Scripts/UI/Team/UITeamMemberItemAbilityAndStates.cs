using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

public class UITeamMemberItemAbilityAndStates : MonoBehaviour
{
    private EMTeamMember _member;

    public  string[] _alilityNameStr;
    public  Text[] _alilityName;
    public  UIPolygon _alility1Value;

    public UIOverallStar _potential;
    public UIOverallStar _overall;
    public UIMultilayerTag _style;

    private RectTransform _textUnknownPotential, _textUnknownOverall;

    public UIStatusProgress _status;

    private bool _init = false;

    void Awake()
    {
        //if (null != _status)
        //{
        //    if (null != _status._mentalTag)
        //    {
        //        foreach (var btn in _status._mentalTag._tags)
        //        {
        //            btn.onClick.AddListener(ClickMental);
        //        }
        //    }

        //    if (null != _status._physicalTag)
        //    {
        //        foreach (var btn in _status._physicalTag._tags)
        //        {
        //            btn.onClick.AddListener(ClickPhysical);
        //        }
        //    }
        //}
    }

    void ClickMental()
    {
        //if(null != _member && _member.mentalInjuredId != 0)
        //{
        //    UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Facility, UIManager.CanvasType.normal);
        //    (UIManager.Instance.GetUI(UIModelName.Facility, UIManager.CanvasType.normal) as UIFacility).OpenRoomPanel((int)EMRoomType.HealthCenter, true, 1);
        //}
    }

    void ClickPhysical()
    {
        //if (null != _member && _member.bodyInjuredId != 0)
        //{
        //    UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Facility, UIManager.CanvasType.normal);
        //    (UIManager.Instance.GetUI(UIModelName.Facility, UIManager.CanvasType.normal) as UIFacility).OpenRoomPanel((int)EMRoomType.HealthCenter, true, 1);
        //}
    }

    public void Show(EMTeamMember member)
    {
        _member = member;

        //for (int i = 0; i < _alilityName.Length; i++)
        //{
        //    _alilityName[i].ShowText(_alilityNameStr[i]);
        //}

        if (_alility1Value != null)
        {
            //_alility1Value.VerticesDistances[0] = (float)_member._data.potential / _member._data.ability.Length / 100;
            //_alility1Value.VerticesDistances[1] = _member._data.bodyEndurance / 100;
            //_alility1Value.VerticesDistances[2] = _member._data.mentalEndurance / 100;
            ////_alility1Value.VerticesDistances[3] = (_member._data.experience+1) / 100;

            ////暂时用年龄
            //float ex = (float)_member._data.Age / 30;
            //if (ex > 1)
            //    ex = 1;
            //_alility1Value.VerticesDistances[3] = ex;

            //_alility1Value.VerticesDistances[4] = _member._data.Overall / 100;
            //_alility1Value.VerticesDistances[5] = _alility1Value.VerticesDistances[0];

            //if (!_init)
            //{
            //    StartCoroutine(Delay());
            //}
        }

        if (_potential != null)
        {
            if (null == _textUnknownPotential)
                _textUnknownPotential = UIManager.Instance.GenerateTextUnknown(_potential.GetComponent<RectTransform>());

            if (_member.Knowledge == 0)
            {
                _textUnknownPotential.gameObject.SetActive(true);
                _potential.gameObject.SetActive(false);
            }
            else
            {
                _textUnknownPotential.gameObject.SetActive(false);
                _potential.gameObject.SetActive(true);
                _potential.Show(_member.Potential / 100, _member.Overall / 100);
            }
        }

        if (_overall != null)
        {
            if (null == _textUnknownOverall)
                _textUnknownOverall = UIManager.Instance.GenerateTextUnknown(_overall.GetComponent<RectTransform>());

            if (_member.Knowledge == 0)
            {
                _textUnknownOverall.gameObject.SetActive(true);
                _overall.gameObject.SetActive(false);
            }
            else
            {
                _textUnknownOverall.gameObject.SetActive(false);
                _overall.gameObject.SetActive(true);
                _overall.Show(_member.Potential / 100, _member.Overall / 100);
            }
        }


        //if (_style != null)
        //{
        //    _style.text = _member._data.style;
        //    _style.hint = new string[_member._data.style.Length];

        //    for (int i = 0; i < _member._data.style.Length; i++)
        //    {
        //        _style.hint[i] = _member.GetStyleHint(_member._data.style[i]);
        //    }
        //}

        ShowStatus();
    }

    IEnumerator Delay()
    {
        _init = true;
        yield return new WaitForFixedUpdate();
        _alility1Value.Refresh();
    }

    void ShowStatus()
    {
       if(null != _status)
        {
            _status.Show(_member);
        }
    }
}
