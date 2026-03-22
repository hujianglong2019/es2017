using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNavStatus : MonoBehaviour
{
    public GameObject _nextMatchDetail;
    public Text _nextMatchDate;
    public Text _nextMatchTime;
    public Image _club1, _club2;
    public Text _club1Name, _club2Name;
    public Text _matchTitle;
    public UICareerNavStatusAbility[] _ability;
    public Text _level;
    public Text _exp;
    public Text _spiritLimitTitle, _stressLimitTitle, _staminaLimitTitle;
    public Text _spiritLimit, _spiritCurrent;
    public Text _stressLimit, _stressCurrent;
    public Text _staminaLimit, _staminaCurrent;
    public Image _role, _roleBg;
    public UICareerSNSInfo _SNSInfo;

    public void OnBtnDetailClick()
    {
        List<int> ids = new List<int>();
        foreach(var id in GameManager.Instance._careerGame._playerTeamMembers)
        {
            ids.Add((int)id);
        }
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.top, 0, ids,null,false,null);
    }

    public void Show()
    {
        EMCareerPlayer player = GameManager.Instance._careerGame._player;

        bool matchExits = false;
        DateTime time = GameManager.Instance._careerGame.CurrentDate;
        int days = 0;
        while(true)
        {
            days++;
            time = time.AddDays(1);
            if (time > GameManager.Instance._careerGame._scheduleManager.EndDay)
                break;

            CfgCareerScheduleDay cfg = GameManager.Instance._careerGame._scheduleManager.GetScheduleOfTheDay(time);
            if (null != cfg)
            {
                foreach (var item in cfg._schedules)
                {
                    if (item._type == EMCareerScheduleType.Event)
                    {
                        foreach (var e in item._events)
                        {
                            if (e._type == CareerActionType.PlayMatch)
                            {
                                matchExits = true;

                                _nextMatchDate.text = GameConst.CurrentTimeFormatCareer(time);
                                _nextMatchTime.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.DAYSLEFT"), days.ToString());
                                _club1.sprite = GameManager.Instance._careerGame._player.GetTeamLogo();
                                _club2.sprite = GameManager.Instance._careerGame._teamManager.GetTeam(e._team.ID)._imageIcon;
                                _club1Name.text = LanguageManager.Instance.GetText(GameManager.Instance._careerGame._player._teamName);
                                _club2Name.text = LanguageManager.Instance.GetText(GameManager.Instance._careerGame._teamManager.GetTeam(e._team.ID)._name);
                                _matchTitle.text = LanguageManager.Instance.GetText(GameManager.Instance._careerGame._teamManager.GetTeam(e._team.ID)._title);
                                break;
                            }
                        }
                    }
                }

                if (matchExits)
                    break;
            }
        }

        Utility.SetActive(_nextMatchDetail, matchExits);
        if (!matchExits)
            _nextMatchDate.text = XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.EMPTY");

        for (int i = 0; i < 5; i++)
        {
            EMCareerCharacter character = (EMCareerCharacter)i;
            _ability[i].Show(character, player.GetCharacterAbilityLevel(character), player.GetAvaliableCharacterAbility(character), player.GetCurrentMaxCharacterAbility(character));
        }
        _level.text = "Lv." + player._level.ToString();
        _exp.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.NEXTLEVEL") + " " + (Mathf.CeilToInt(player.LEVELUP_EXP - player.GameExp)).ToString() + "EXP";
        _spiritLimit.text = player._spiritCurrent.ToString() + "/";
        _spiritCurrent.text = player._spiritLimit.ToString();
        _stressLimit.text = player._stressCurrent.ToString() + "/";
        _stressCurrent.text = player._stressLimit.ToString();
        _staminaLimit.text = player._staminaCurrent.ToString() + "/";
        _staminaCurrent.text = player._staminaLimit.ToString();
        _spiritLimitTitle.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.SPIRITUPPERLIMIT");
        _stressLimitTitle.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.STRESSUPPERLIMIT");
        _staminaLimitTitle.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.STAMINAUPPERLIMIT");

        _role.sprite = _roleBg.sprite = player.GetRoleHalfImage();

        _SNSInfo.Show();

        Utility.SetActive(gameObject, true);

        transform.SetAsLastSibling();

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    void Update()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (!(UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] is UICareerNavigationBar))
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnBtnDetailClick();
        }
    }
}
