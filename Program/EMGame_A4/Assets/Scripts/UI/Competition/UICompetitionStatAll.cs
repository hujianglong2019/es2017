using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UICompetitionStatAll : MonoBehaviour
{
    public Text _personStatTitle;
    public RectTransform _personStat;
    public Toggle[] _personStatBtn;

    public Text _teamStatTitle;
    public RectTransform _teamStat;
    public Toggle[] _teamStatBtn;

    public float _openWidth;
    public float _closeWidth;

    protected float _personStatWidth;
    protected float _teamStatWidth;

    protected EMSeason _season;

    protected bool _inited = false;

    void Init()
    {
        if (_inited)
            return;
        _inited = true;

        foreach (var b in _personStatBtn)
        {
            b.isOn = false;
            b.onValueChanged.AddListener(OnToggleValueChanged);
        }

        foreach (var b in _teamStatBtn)
        {
            b.isOn = false;
            b.onValueChanged.AddListener(OnToggleValueChanged);
        }

        _personStat.sizeDelta = new Vector2(_openWidth, _personStat.sizeDelta.y);
        _teamStat.sizeDelta = new Vector2(_closeWidth, _personStat.sizeDelta.y);
        _personStatWidth = _openWidth;
        _teamStatWidth = _closeWidth;
    }

    public void Show(EMSeason season)
    {
        Init();

        _season = season;
        _personStat.sizeDelta = new Vector2(_openWidth, _personStat.sizeDelta.y);
        _teamStat.sizeDelta = new Vector2(_closeWidth, _personStat.sizeDelta.y);
        _personStatWidth = _openWidth;
        _teamStatWidth = _closeWidth;


        foreach (var b in _personStatBtn)
        {
            b.isOn = false;
            b.GetComponent<UICompetitionStat>().Show(_season);
        }

        foreach (var b in _teamStatBtn)
        {
            b.isOn = false;
            b.GetComponent<UICompetitionStatTeam>().Show(_season);
        }

        _personStatBtn[0].isOn = true;
        _personStatTitle.ShowText(_personStatBtn[0].GetComponent<UICompetitionStat>()._title);
    }

    void OnToggleValueChanged(bool value)
    {
        foreach (var b in _personStatBtn)
        {
            if(b.isOn)
            {
                _personStatWidth =  _openWidth ;
                _teamStatWidth =  _closeWidth ;

                b.GetComponent<UICompetitionStat>().Show(_season);
                _personStatTitle.ShowText(b.GetComponent<UICompetitionStat>()._title);
                break;
            }
            
        }

        foreach (var b in _teamStatBtn)
        {
            if (b.isOn)
            {
                _personStatWidth = _closeWidth;
                _teamStatWidth = _openWidth;
                b.GetComponent<UICompetitionStatTeam>().Show(_season);
                _teamStatTitle.ShowText(b.GetComponent<UICompetitionStatTeam>()._title);
                break;
            }
        }
    }

    public float _openSpeed = 20f;
    void Update()
    {
        float c1 = iTween.FloatUpdate(_personStat.sizeDelta.x, _personStatWidth, _openSpeed);
        float c2 = iTween.FloatUpdate(_teamStat.sizeDelta.x, _teamStatWidth, _openSpeed);

        _personStat.sizeDelta = new Vector2(c1, _personStat.sizeDelta.y);
        _teamStat.sizeDelta = new Vector2(c2, _teamStat.sizeDelta.y);
    }

}
