using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;
using TMPro;

public class UICommunication : UIBase
{
    public TextMeshProUGUI _avaliableTimes;
    public UIScrollView2 _scroll;
    public UIContentResize _scrollContent;

    //public TMP_Text _clubInfo, _clubClaim;
    public TextMeshProUGUI _thisMonthCup;
    public List<UICommunicationPlanItem> _interestPlan;
    public List<UICommunicationPlanItem> _noInterestPlan;

    public RectTransform _playerRelationPosition;

    public List<UICommunicationTeamInfo> _otherRelations;
    public int _otherRelationCountPerLine = 4;
    public float _otherRelationGapHorizontal, _otherRelationGapVertical;

    public List<UICommunicationTrainItem> _trainingItems;
    public float _trainItemGap = 5;

    private bool _init;
    private List<EMClub> _clubs;
    private UICenter _center;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.text = "word.teamcommunication";
        _center.ShowTime(false);
    }

    void Init()
    {
        if(!_init)
        {
            _scroll.Init(new UIScrollView2.ItemUpdateDeleget(OnScrollUpdate));
            _init = true;
        }
    }

    bool OnScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _clubs.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICommunicationTeamInfo>().Show(_clubs[index]);

        return true;
    }

    public void ShowClubDetail(int index)
    {
        if (index >= _clubs.Count)
            return;

        EMClub club = _clubs[index];

        if(null != club.joinCupID && club.joinCupID.Count > 0)
        {
            Utility.SetActive(_thisMonthCup.gameObject, true);
            string cups = "";
            for(int i = 0; i < club.joinCupID.Count; i ++)
            {
                cups += XL.Game.Language.Language.Instance.GetText(LuaManager.Instance.GetCup(club.joinCupID[i]).name);
                if (i != club.joinCupID.Count - 1)
                    cups += ",";
            }
            _thisMonthCup.text = string.Format(XL.Game.Language.Language.Instance.GetText("communication.joincup{0:S}"), cups);
        }
        else
        {
            Utility.SetActive(_thisMonthCup.gameObject, false);
        }

        for (int i = 0; i < _interestPlan.Count; i++)
        {
            _interestPlan[i].Show(club.interest[i]);
            _noInterestPlan[i].Show(club.uninterest[i]);
        }

        float position = club.relationData.relationValue / 150;
        if (position > 1) position = 1;
        if (position < -1) position = -1;
        _playerRelationPosition.anchoredPosition = new Vector2(position * 255, 0);

        foreach (var item in _otherRelations)
        {
            Utility.SetActive(item.gameObject, false);
        }

        for (int i = 0; i < _clubs.Count; i++)
        {
            if (i != index && club.relationData.GetRelationState(_clubs[i], club) != ClubRelation.RelationState.Normal)
                GetOtherRelationItem().Show(_clubs[i], club);
        }

        //显示训练信息
        LuaManager.CfgCommunicationExp cfgExp = LuaManager.Instance.GetCfgCommunicationExp(club.GetCommunication().exp);
        LuaManager.CfgCommunicationSkill cfgSkill = LuaManager.Instance.GetCfgCommunicationSkill(club.GetCommunication().skill);

        for (int i = 0; i < 5; i++)
        {
            if(_trainingItems.Count <= i)
            {
                UICommunicationTrainItem item = Instantiate(_trainingItems[0]);
                RectTransform template = _trainingItems[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - (template.sizeDelta.y + _trainItemGap) * _trainingItems.Count);
                _trainingItems.Add(item);
            }
            _trainingItems[i].Show(i, cfgExp, cfgSkill);
        }
    }

    public void ClickScrollItem(GameObject go)
    {
        int index = int.Parse(go.name);
        _scroll.SelectedIndex = index;
        ShowClubDetail(index);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ClubCommunication, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        Init();
        base.Open(argument);

        string t = Language.Instance.GetText("word.weekavaliablecommunicatetimes{0:S}");
        t = string.Format(t, GameManager.Instance._game.communicationTimes.ToString());
        _avaliableTimes.text = t;

        _clubs = new List<EMClub>();
        EMTeam playerTeam = GameManager.Instance._game.GetPlayerTeam();
        foreach (var team in playerTeam.GetCurrentLeague().GetCurrentSeason()._teams)
        {
            if(team != playerTeam._data.id)
            {
                _clubs.Add(GameManager.Instance._game.GetTeam(team).GetClub());
            }
        }

        _scroll.Reload(_clubs.Count);
        _scrollContent.Init();
        _scroll.SelectedIndex = 0;
        ShowClubDetail(0);
    }

    public override void Reopen()
    {
        base.Reopen();

        string t = Language.Instance.GetText("word.weekavaliablecommunicatetimes{0:S}");
        t = string.Format(t, GameManager.Instance._game.communicationTimes.ToString());
        _avaliableTimes.text = t;

        _scroll.Refresh();
        _scroll.SelectedIndex = _scroll.SelectedIndex;
        ShowClubDetail(_scroll.SelectedIndex);
    }

    UICommunicationTeamInfo GetOtherRelationItem()
    {
        for(int i = 0; i < _otherRelations.Count; i ++)
        {
            if (!_otherRelations[i].gameObject.activeSelf)
                return _otherRelations[i];
        }

        UICommunicationTeamInfo relationItem = Instantiate(_otherRelations[0]);
        _otherRelations.Add(relationItem);
        RectTransform template = _otherRelations[0].GetComponent<RectTransform>();
        relationItem.transform.SetParent(template.parent);
        relationItem.transform.localScale = template.localScale;
        relationItem.transform.localPosition = Vector3.zero;
        float ratio = template.localScale.x;
        relationItem.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + ((_otherRelations.Count - 1) % _otherRelationCountPerLine) * (template.sizeDelta.x * ratio + _otherRelationGapHorizontal), template.anchoredPosition.y - (_otherRelations.Count / _otherRelationCountPerLine + (_otherRelations.Count % _otherRelationCountPerLine == 0 ? -1 : 0)) * (template.sizeDelta.y * ratio + _otherRelationGapVertical));
        return relationItem;
    }
}
