using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Linq;
using XL.Game.Language;

[ExecuteInEditMode]
public class UICalenderDay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image _dayTextTodayBg;
    public Text _dayText;
    public GameObject _transferDateText;

    public UIClubIcon _clubIcon;
    public UICompetitionIcon _competitionIcon;
    public Text _competitionPhase;

 
    public RectTransform _disablePanel;
    public Color _disableColor1;
    public Color _disableColor2;

    public RectTransform _cupSchedulePanel;
    public RectTransform _schedulePanel;
    public Text _score;
    public Color _scoreWin;
    public Color _scoreLose;
    public Color _scoreDraw;

    public UICalenderDayDetail _dayDetail;

    public UICupIcon _cup;
    public GameObject _cupBg, _cupRedBg;

    private bool _bActive;
    private DateTime _dateTime;
    private EMMatch _match;

    void Awake()
    {
        _cupSchedulePanel.gameObject.SetActive(false);
        _schedulePanel.gameObject.SetActive(false);
    }

    void Update()
    {
#if UNITY_EDITOR
        /* float panelWidth = this.transform.parent.GetComponent<RectTransform>().rect.width;
         float panelHeight = this.transform.parent.GetComponent<RectTransform>().rect.height;
         RectTransform dayUI = this.GetComponent<RectTransform>();
         dayUI.localScale = Vector3.one;
         dayUI.pivot = new Vector2(0, 1);
         dayUI.sizeDelta = new Vector2(panelWidth / 7 - 2, panelHeight / 6 - 2);*/
#endif
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(_match!=null)
        {
            _dayDetail.gameObject.SetActive(true);
            _dayDetail.ShowDetail(_match);

            _dayDetail.GetComponent<RectTransform>().SetAsLastSibling();

            Vector3 pos = this.GetComponent<RectTransform>().position;

            Vector3 ScreenPos = UIManager.Instance._uiCamera.WorldToScreenPoint(pos);

            CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
            Vector3 testPos = new Vector3(ScreenPos.x * scaler.referenceResolution.x / Screen.width, ScreenPos.y * scaler.referenceResolution.y / Screen.height, ScreenPos.z);
            testPos.x += this.GetComponent<RectTransform>().sizeDelta.x +10;

            if (testPos.y - _dayDetail.GetComponent<RectTransform>().sizeDelta.y < 0)
            {
                testPos.y +=  _dayDetail.GetComponent<RectTransform>().sizeDelta.y - testPos.y;
            }

            testPos = new Vector3(testPos.x*Screen.width/scaler.referenceResolution.x, testPos.y * Screen.height / scaler.referenceResolution.y, testPos.z);
            Vector3 newPos =  UIManager.Instance._uiCamera.ScreenToWorldPoint(testPos);

           _dayDetail.GetComponent<RectTransform>().position = newPos;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _dayDetail.gameObject.SetActive(false);
    }

    public void ShowDayInfo(DateTime day,bool isActive)
    {
        _dateTime = day;

        if (day == GameManager.Instance._game.CurrentDate)
            _dayTextTodayBg.enabled = true;
        else _dayTextTodayBg.enabled = false;

        _dayText.text = day.Day.ToString();

        //1.转会期
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        EMCompetition cp = team.GetCurrentLeague();
        if (cp.IsInTransferDate(_dateTime.DayOfYear))
        {
            _transferDateText.gameObject.SetActive(true);
        }
        else
        {
            _transferDateText.gameObject.SetActive(false);
        }

        _bActive = isActive;

        if(_bActive)
        {
            if(day>= GameManager.Instance._game.CurrentDate)
            {
                _disablePanel.gameObject.SetActive(false);
            }
            else
            {
                _disablePanel.gameObject.SetActive(true);
                _disablePanel.GetComponent<Image>().color = _disableColor2;
            }
        }
        else
        {
            _disablePanel.gameObject.SetActive(true);
            _disablePanel.GetComponent<Image>().color = _disableColor1;
        }

        _clubIcon.gameObject.SetActive(false);
        _cupSchedulePanel.gameObject.SetActive(false);
        _schedulePanel.gameObject.SetActive(false);
        _score.gameObject.SetActive(false);

        //杯赛信息
        if (day.Year == GameManager.Instance._game.CurrentDate.Year)
        {
            int cupID = 0;
            //bool haveCup = false;
            foreach (var c in GameManager.Instance._game._cup)
            {
                //if (c.isFirstDay(day))
                //{
                //}
                if (c.playerJoin && c.isUnderWay(day))
                {
                    cupID = c.cupID;
                    //haveCup = true;
                }
            }

            if (cupID > 0)
            {
                _cup.Show(cupID);
                _cupBg.SetActive(true);
            }
            else
            {
                _cup.gameObject.SetActive(false);
                _cupBg.SetActive(false);
            }
            //_cupBg.SetActive(haveCup);
        }
        else
        {
            _cup.gameObject.SetActive(false);
            _cupBg.SetActive(false);
            //_cupBg.SetActive(false);
        }

        _match = null;
    }

    public void ShowMatch(EMMatch matchData, bool isCupSchedule = false)
    {
        _match = matchData;

        if (isCupSchedule)
        {
            _cupSchedulePanel.gameObject.SetActive(true);
            _schedulePanel.gameObject.SetActive(false);
        }
        else
        {
            _cupSchedulePanel.gameObject.SetActive(false);
            _schedulePanel.gameObject.SetActive(true);
        }


        ShowMatchEnemy();

        //1.联赛比赛
        if(!_match.IsFriendMatch)
        {
            _competitionIcon.Show(GameManager.Instance._game.GetCompetition(_match.CompetitionId));
            _competitionPhase.text = _match.phaseText + " " + _match.roundText;
        }
            
        //2.杯赛比赛

        //3.友谊赛比赛
        if(_match.IsFriendMatch)
        {
            ShowFirendly();
        }

        //4.比赛结果
        ShowMatchEnd();

    }

    //比赛对手显示
    void ShowMatchEnemy()
    {
        int enemyTeamId = _match.Team1Id;
        if (GameManager.Instance._game.IsPlayerTeam(_match.Team1Id))
            enemyTeamId = _match.Team2Id;

        int clubId = GameManager.Instance._game.GetTeam(enemyTeamId)._data.clubId;
        EMClub club = GameManager.Instance._game.GetClub(clubId);
        _clubIcon.ShowIcon(club);
    }

    void ShowFirendly()
    {
        _competitionPhase.gameObject.SetActive(false);
        _competitionIcon._textMeshNameShort.text = Language.Instance.GetText("STRINGS.UI.CALENDAR.FRIENDLYMATCH");
    }

    //比赛结果显示
    void ShowMatchEnd()
    {
        int enemyTeamId = _match.Team1Id;
        if (GameManager.Instance._game.IsPlayerTeam(_match.Team1Id))
            enemyTeamId = _match.Team2Id;

        _score.gameObject.SetActive(false);

        if (_match.IsEnd)
        {
            _score.text = _match.Result.scroe[0].ToString() + " - " + _match.Result.scroe[1].ToString();

            if (_match.Result.scroe[0] > _match.Result.scroe[1])
            {
                if (_match.Team1.IsPlayerTeam())
                {
                    _score.color = _scoreWin;
                }
                else
                {
                    _score.color = _scoreLose;
                }
            }
            else
            {
                if (_match.Team1.IsPlayerTeam())
                {
                    _score.color = _scoreLose;
                }
                else
                {
                    _score.color = _scoreWin;
                }
            }

            _score.gameObject.SetActive(true);
        }
    }

    public void ShowRedCupSchedule(EMCup cup)
    {
        if(cup.isUnderWay(_dateTime))
        {
            _cupRedBg.SetActive(false);
            _cupRedBg.SetActive(true);
        }
    }

    public void ShowAdditionalCupShedule(EMCup cup)
    {
        if (cup.isUnderWay(_dateTime))
        {
            _cup.Show(cup.cupID);
            _cupBg.SetActive(true);
        }
    }

    public void RemoveAdditionalCupShedule(EMCup cup)
    {
        if (cup.isUnderWay(_dateTime))
        {
            _cup.gameObject.SetActive(false);
            _cupBg.SetActive(false);
        }
    }
}
