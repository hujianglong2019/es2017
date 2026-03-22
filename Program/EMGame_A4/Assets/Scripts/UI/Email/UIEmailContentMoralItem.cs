using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentMoralItem : MonoBehaviour
{
    public UITeamMemberHead _head;
    public Image _beforeArrow;
    public Image _afterArrow;

    public void ShowItem(EMTeamMember member,MoraleState before,MoraleState after)
    {
        _head.Show(member);
        SetArrow(_beforeArrow,before);
        SetArrow(_afterArrow, after);
    }

    void SetArrow(Image _morale,MoraleState state)
    {
        if (null != _morale)
        {
            //显示对应士气图标
            _morale.sprite = ResourceManager.FindSprite("UI/common", "morale");
            switch (state)
            {
                case MoraleState.High:
                    _morale.color = new Color(0, 1, 0, 1);
                    _morale.transform.localEulerAngles = new Vector3(0, 0, 0);
                    break;
                case MoraleState.Good:
                    _morale.color = new Color(0.5f, 1, 0, 1);
                    _morale.transform.localEulerAngles = new Vector3(0, 0, -45);
                    break;
                case MoraleState.Normal:
                    _morale.color = new Color(1, 1, 0, 1);
                    _morale.transform.localEulerAngles = new Vector3(0, 0, -90);
                    break;
                case MoraleState.Bad:
                    _morale.color = new Color(1, 0.5f, 0, 1);
                    _morale.transform.localEulerAngles = new Vector3(0, 0, -135);
                    break;
                case MoraleState.Poor:
                    _morale.color = new Color(1, 0, 0, 1);
                    _morale.transform.localEulerAngles = new Vector3(0, 0, -180);
                    break;
            }
        }
    }
}
