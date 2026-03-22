using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.EventSystems;

public class UICalenderCupItem : MonoBehaviour {

    public int _heightStart;
    public int _heightShow;
    public int _currentHeight;

    public Button _btnShow;
    public Button _btnSign;

    public Text _btnCupName;
    public Text _cupName;
    public Text _date;
    public Text _teamCount;
    public Text _bouns;

    protected EMCompetition _cup;
    private EMSeason _cupData;
    private UIScrollView2 _scrollView2;

    void Awake()
    {
        _currentHeight = _heightStart;
        _btnShow.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSelected);
    }

    void OnEnable()
    {
        Vector2 startSize = this.GetComponent<RectTransform>().sizeDelta;
        this.GetComponent<RectTransform>().sizeDelta = new Vector2(startSize.x, _currentHeight);
    }

    void Update()
    {
        Vector2 startSize = this.GetComponent<RectTransform>().sizeDelta;
        float h = iTween.FloatUpdate(this.GetComponent<RectTransform>().sizeDelta.y, (float)_currentHeight, 20f);
        this.GetComponent<RectTransform>().sizeDelta = new Vector2(startSize.x, h);
    }

    void OnSelected()
    {
        foreach(var item in _scrollView2._items)
        {
             item.GetComponent<UICalenderCupItem>().OnDisSelected();
        }
        _currentHeight = _heightShow;

        //(UIManager.Instance.GetUI(UIModelName.Calendar,UIManager.CanvasType.normal) as UICalender).ShowMatch(_cupData.GetAllMatchs());
    }

    public void OnDisSelected()
    {
        _currentHeight =_heightStart;

        (UIManager.Instance.GetUI(UIModelName.Calendar, UIManager.CanvasType.normal) as UICalender).ShowMatch(null);
    }

    public void ShowCupItem(UIScrollView2 scrollView2, EMCompetition competion, int year,int startDayIndex)
    {
        _scrollView2 = scrollView2;
        _cup = competion;
        _cupData = _cup.GetSeason(year, startDayIndex);
        _btnCupName.text = _cup.Const.name;
         _cupName.text = _cup.Const.name;
 
        _date.text =  _cup.GetSeason(year, startDayIndex)._startYear.ToString();
        _teamCount.text = _cup.Const.teamCount.ToString();
        _bouns.text =  _cup.Const.bonus.ToString()+"$";
    }

    public void SignUpCup()
    {
        _cupData.SignUp(GameManager.Instance._game.GetPlayerTeam()._data.id);
        UIManager.Instance.GetUI(UIModelName.Calendar, UIManager.CanvasType.normal).Open();
    }

    public void CancelCup()
    {
        //_cupData.CancelSignUp(GameManager.Instance._game.GetPlayerTeam()._data.id);
        UIManager.Instance.GetUI(UIModelName.Calendar, UIManager.CanvasType.normal).Open();
    }

    public void SelectCupItem()
    {

    }

}
