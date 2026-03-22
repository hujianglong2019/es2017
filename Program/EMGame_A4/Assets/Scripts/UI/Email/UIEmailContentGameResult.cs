using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;
using UnityEngine.EventSystems;

public class UIEmailContentGameResult : UIEmailContentItem
{
    #region
    protected EmailData.GameResult _resultData;
    private EMMatch thisMatch;
    protected List<EMTeamMember> _member;

    public List<Text> MemberFans;
    public List<TextMeshProUGUI> _textMeshName;

    private List<long> memberFee = new List<long>();
    private List<string> memberName = new List<string>();
    private List<UIClubPlayerFee> _uiClubPlayerFees = new List<UIClubPlayerFee>();

    public UIClubPlayerFee _item;
    public UIClubPlayerFee _totalItem;

    public GameObject parent;

    public Button _btnAccountMask;
    public Button _btnMoraleMask;
    public RectTransform _moraleMask;
    public Text _des;
    public UIClubGameEndMoraleItem _moraleItem;

    private List<UIClubGameEndMoraleItem> _moraleList = new List<UIClubGameEndMoraleItem>();
    public List<UIClubGameEndEnduranceItem> _enduranceItem;
    public List<UIClubGameEndExpItem> _exp;
    public List<UIClubGameEndSkillItem> _skillItem;

    //public RectTransform[] _itemPos;

    List<TransactionItem> _transactions;

    private long _playerFee = 0;

    public UIScalePanel[] _uisp;

    public UIScrollViewLayoutGroup _matchResults;
    public Button _btnMatchResultsMask;

    public Text _credit;

    EMMatch.DMatchResultPerson[] team1;

    public UIScalePanel _fansPanel, _endurancePanel, _expPanel, _skillPanel;
    public UIContentResize _skillResize;

    #endregion

    bool OnUpdateMatchResultItem(int index,GameObject item)
    {
        if (index >= thisMatch.Result.history.Count)
            return false;

        item.GetComponent<UIClubMatchResultItem>().Show(thisMatch,index);
        return true;
    }

    public void PlayerFee()
    {
        memberFee.Clear();
        memberName.Clear();

        memberFee.Add(Convert.ToInt64(thisMatch.Result.matchRevenue));
        memberName.Add("STRINGS.UI.EMAIL.GAMEEND.GAMEREVENUE");

        for (int i = 0; i < team1.Length; i++)
        {
            if (i < _transactions.Count)
            {
                memberFee.Add(_transactions[i].cost);
                memberName.Add(_transactions[i].title);
            }
        }
        ShowFee();
    }

    private void ShowFee()
    {
        _playerFee = 0;
        for (int i = _uiClubPlayerFees.Count - 1; i >= 0; i--)
        {
            DestroyImmediate(_uiClubPlayerFees[i].gameObject);
        }
        _uiClubPlayerFees.Clear();
        int index = 0;

        for (int i = 0; i < memberFee.Count; i++)
        {
            if (memberFee[i] != 0)
            {
                UIClubPlayerFee go = Instantiate(_item);
                _uiClubPlayerFees.Add(go);
                go.Show(memberName[i], memberFee[i]);
                go.transform.SetParent(parent.transform);
                go.transform.localPosition = new Vector3(0, 0 + (index + 1) * -40, 0);
                go.transform.localScale = Vector3.one;
                index++;
            }
        }
        _totalItem.transform.SetParent(parent.transform);
        _totalItem.transform.localPosition = new Vector3(0, _uiClubPlayerFees[_uiClubPlayerFees.Count - 1].transform.localPosition.y + -70, 0);
        parent.transform.localPosition = new Vector3(0, 24, 0);

        _btnAccountMask.GetComponent<UIScalePanel>()._heightShow = 50 + 40 * index;

        //_itemPos[1].GetComponent<UIScalePanel2>()._heightStart = _btnAccountMask.GetComponent<UIScalePanel>()._heightShow + 37;

        for (int i = 0; i < memberFee.Count; i++)
        {
            _playerFee += memberFee[i];
        }
        _totalItem.Show("STRINGS.UI.BUSINESS.TOTAL", _playerFee);
    }

    private void ShowMatchResult()
    {
        _matchResults.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnUpdateMatchResultItem), thisMatch.Result.history.Count);

        GameObject item = _matchResults.GetComponent<UIScrollViewLayoutGroup>()._item;
        float cellHeight = item.GetComponent<LayoutElement>().preferredHeight + _matchResults.GetComponent<VerticalLayoutGroup>().spacing;
        float allHeight = thisMatch.Result.history.Count * cellHeight;
        UIScalePanel matchPanel = _btnMatchResultsMask.GetComponent<UIScalePanel>();
        matchPanel._heightShow = (int)allHeight;
        matchPanel.ReSetPanel();
        //_itemPos[0].GetComponent<UIScalePanel2>()._heightStart = _btnMatchResultsMask.GetComponent<UIScalePanel>()._heightShow + 37;
    }

    void MoraleValue()
    {
        for (int i = _moraleList.Count - 1; i >= 0; i--)
        {
            DestroyImmediate(_moraleList[i].gameObject);
        }
        _moraleList.Clear();
        for (int i = 0; i < _member.Count; i++)
        {
            UIClubGameEndMoraleItem morale = Instantiate(_moraleItem);
            morale.transform.SetParent(_moraleMask.transform);
            morale.transform.localPosition = Vector3.zero;
            morale.transform.localScale = Vector3.one;
            morale.GetComponent<RectTransform>().anchoredPosition = new Vector2(0.5f, -40 * i);
            _moraleList.Add(morale);
            morale.Show(_member[i], team1[i].addEmotion, team1[i].originalEmotion);
        }
        _btnMoraleMask.GetComponent<UIScalePanel>()._heightShow = (-(int)_moraleList[_moraleList.Count - 1].gameObject.transform.localPosition.y) + 44;
        _btnMoraleMask.GetComponent<UIScalePanel>().ReSetPanel();
        //_itemPos[2].GetComponent<UIScalePanel2>()._heightStart = _btnMoraleMask.GetComponent<UIScalePanel>()._heightShow + 40;
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        if (_data.data is List<object>)
        {
            List<object> d = _data.data as List<object>;
            _resultData = d[0] as EmailData.GameResult;
            _transactions = d[1] as List<TransactionItem>;
            //_member = d[2] as List<EMTeamMember>;
        }
        else if (_data.data is EmailData.GameResult)
        {
            _resultData = _data.data as EmailData.GameResult;
            _transactions = new List<TransactionItem>();
        }
        _member = new List<EMTeamMember>();
        thisMatch = _resultData._match;

        team1 = thisMatch.Result.GetTotalTeam1Player();

        PlayerFee();

        /** Only Team1 is Player **
        if (thisMatch.Team2.IsPlayerTeam())
        {
            for (int i = 0; i < team2.Length; i++)
            {
                EMMatch.DMatchResultPerson ResultPerson = team2[i];

                int fans = ResultPerson.AddFans + ResultPerson.addFans_MediaImpression;

                if (!_data.bRead)
                {
                    GameManager.Instance._game.GetTeamMember(ResultPerson.teamMemberId).Followers += fans;
                }
                   
                if (fans > 0)
                {
                    MemberFans[i].text = "+" + fans.ToString();
                    MemberFans[i].color = new Vector4(167 / 255f, 236 / 255f, 104 / 255f, 1);

                    if (ResultPerson.addFans_MediaImpression>0)
                    {
                        MemberFans[i].text += "(" + ResultPerson.addFans_MediaImpression.ToString() + ")";
                        if (MemberFans[i].GetComponent<UIHintCustom>() == null)
                        {
                            MemberFans[i].gameObject.AddComponent<UIHintCustom>();
                        }

                        MemberFans[i].GetComponent<UIHintCustom>()._content = Language.Instance.GetText("STRINGS.UI.BUSINESS.INFLUENCE_AUDIENCE") + "(" + ResultPerson.addFans_MediaImpression.ToString() + ")";
                    }
                }
                else
                {
                    MemberFans[i].text = ResultPerson.AddFans.ToString();
                    MemberFans[i].color = new Vector4(229 / 255f, 86 / 255f, 87 / 255f, 1);

                    if (MemberFans[i].GetComponent<UIHintCustom>() == null)
                    {
                        MemberFans[i].gameObject.AddComponent<UIHintCustom>();
                    }

                    MemberFans[i].GetComponent<UIHintCustom>()._content = "";
                }
                // MemberFans[i].transform.parent.GetComponent<Text>().text = GameManager.Instance._game.GetTeamMember(thisMatch.Result.team2[i].teamMemberId)._data.nickName.ToString();
                for (int j = 0; j < _textMeshName.Count; j++)
                {
                    _textMeshName[j].text = "<link=\"ai_teammember:" + _member[j]._data.id.ToString() + "\">" + _member[j]._data.nickName + "</link>";
                }           
            }
        }
        else **/
        {
            for (int i = 0; i < team1.Length; i++)
            {
                EMMatch.DMatchResultPerson ResultPerson = team1[i];
                _member.Add(GameManager.Instance._game.GetTeamMember(team1[i].teamMemberId));

                int fans = ResultPerson.AddFans + ResultPerson.addFans_MediaImpression;

                if(i >= MemberFans.Count)
                {
                    Text newFans = Instantiate(MemberFans[0]);
                    RectTransform template = MemberFans[0].GetComponent<RectTransform>();
                    newFans.transform.SetParent(template.parent);
                    newFans.transform.localScale = Vector3.one;
                    newFans.transform.localPosition = Vector3.zero;
                    newFans.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - i * template.sizeDelta.y);
                    MemberFans.Add(newFans);
                }
                Utility.SetActive(MemberFans[i].gameObject, true);
                if (ResultPerson.AddFans > 0)
                {
                    MemberFans[i].text = "+" + fans.ToString();
                    MemberFans[i].color = new Vector4(167 / 255f, 236 / 255f, 104 / 255f, 1);

                    if (ResultPerson.addFans_MediaImpression > 0)
                    {
                        MemberFans[i].text += "(" + ResultPerson.addFans_MediaImpression.ToString() + ")";
                        if (MemberFans[i].GetComponent<UIHintCustom>() == null)
                        {
                            MemberFans[i].gameObject.AddComponent<UIHintCustom>();
                        }

                        MemberFans[i].GetComponent<UIHintCustom>()._content = Language.Instance.GetText("STRINGS.UI.BUSINESS.INFLUENCE_AUDIENCE") + "(" + ResultPerson.addFans_MediaImpression.ToString() + ")";
                    }
                }
                else
                {
                    MemberFans[i].text = ResultPerson.AddFans.ToString();
                    MemberFans[i].color = new Vector4(229 / 255f, 86 / 255f, 87 / 255f, 1);
                }
                //  MemberFans[i].transform.parent.GetComponent<Text>().text = GameManager.Instance._game.GetTeamMember(thisMatch.Result.team1[i].teamMemberId)._data.nickName.ToString();

                if (i >= _textMeshName.Count)
                {
                    TextMeshProUGUI newName = Instantiate(_textMeshName[0]);
                    RectTransform template = _textMeshName[0].GetComponent<RectTransform>();
                    newName.transform.SetParent(template.parent);
                    newName.transform.localScale = Vector3.one;
                    newName.transform.localPosition = Vector3.zero;
                    newName.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - i * 40);
                    _textMeshName.Add(newName);
                }
                Utility.SetActive(_textMeshName[i].gameObject, true);
                _textMeshName[i].text = "<link=\"ai_teammember:" + _member[i]._data.id.ToString() + "\">" + _member[i]._data.nickName + "</link>";
            }

            for (int i = team1.Length; i < MemberFans.Count; i++)
            {
                Utility.SetActive(MemberFans[i].gameObject, false);
            }
            for (int i = team1.Length; i < _textMeshName.Count; i++)
            {
                Utility.SetActive(_textMeshName[i].gameObject, false);
            }

            _fansPanel._heightShow = 40 * team1.Length;
            _fansPanel.ReSetPanel();
        }

        if (thisMatch.Result.scroe[0] > thisMatch.Result.scroe[1])
        {
            _des.text= string.Format("STRINGS.UI.EMAIL.GAMEEND.GAMERESULTWIN", thisMatch.Result.scroe[0] + "-" + thisMatch.Result.scroe[1], thisMatch.Club2._data.name);
        }
        else
        {
            _des.text = string.Format("STRINGS.UI.EMAIL.GAMEEND.GAMERESULTDEFEATED", thisMatch.Result.scroe[0] + "-" + thisMatch.Result.scroe[1], thisMatch.Club2._data.name);
        }
 
        ShowMatchResult();
        MoraleValue();
        for (int i = 0; i < _uisp.Length; i++)
        {
            _uisp[i].ReSetPanel();
        }
        //for (int i = 0; i < _itemPos.Length; i++)
        //{
        //    _itemPos[i].GetComponent<UIScalePanel2>().ReSetPanel();
        //}

        for (int i = 0; i < team1.Length; i++)
        {
            if(i >= _enduranceItem.Count)
            {
                UIClubGameEndEnduranceItem item = Instantiate(_enduranceItem[0]);
                RectTransform template = _enduranceItem[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.transform.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - template.sizeDelta.y * i);
                _enduranceItem.Add(item);
            }
            Utility.SetActive(_enduranceItem[i].gameObject, true);
            if (i >= _exp.Count)
            {
                UIClubGameEndExpItem item = Instantiate(_exp[0]);
                RectTransform template = _exp[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.transform.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - template.sizeDelta.y * i);
                _exp.Add(item);
            }
            Utility.SetActive(_exp[i].gameObject, true);
            if (i >= _skillItem.Count)
            {
                UIClubGameEndSkillItem item = Instantiate(_skillItem[0]);
                RectTransform template = _skillItem[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.transform.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - template.sizeDelta.y * i);
                _skillItem.Add(item);
            }
            Utility.SetActive(_skillItem[i].gameObject, true);

            int addEndurance = team1[i].addEndurance;

            float addExp = team1[i].addExp;
            string noAddSeason = team1[i].noAddExpReason;

            _enduranceItem[i].Show(_member[i], addEndurance);
            _exp[i].Show(_member[i], addExp, noAddSeason);

            if (null != team1[i].skillItems)
            {
                List<EMTeamMember.MemberSkillItem> skillItems = (null != team1[i].skillItems && team1[i].skillItems.Count > 0) ? team1[i].skillItems[team1[i].skillItems.Count - 1] : new List<EMTeamMember.MemberSkillItem>();
                _skillItem[i].Show(_member[i], skillItems);
            }
            else
            {
                if(null != team1[i].heroUnderstand)
                {
                    Dictionary<string, int> understands = team1[i].heroUnderstand;
                    _skillItem[i].Show(_member[i], understands);
                }
                else
                    _skillItem[i].Show(_member[i], new List<EMTeamMember.MemberSkillItem>());
            }
        }
        for (int i = team1.Length; i < _enduranceItem.Count; i++)
        {
            Utility.SetActive(_enduranceItem[i].gameObject, false);
        }
        for (int i = team1.Length; i < _exp.Count; i++)
        {
            Utility.SetActive(_exp[i].gameObject, false);
        }
        for (int i = team1.Length; i < _skillItem.Count; i++)
        {
            Utility.SetActive(_skillItem[i].gameObject, false);
        }

        _skillResize.Init();

        _endurancePanel._heightShow = 40 * team1.Length;
        _expPanel._heightShow = 40 * team1.Length;
        _skillPanel._heightShow = 37 + (int)_skillResize.GetComponent<RectTransform>().sizeDelta.y;
        _endurancePanel.ReSetPanel();
        _expPanel.ReSetPanel();
        _skillPanel.ReSetPanel();

        _credit.text = "x " + (thisMatch.Result.history.Count * 1);
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        GameManager.Instance._game._finance.Income(_data.time, "STRINGS.UI.EMAIL.GAMEEND.GAMEREVENUE", _playerFee, TransactionItem.IncomeType.GameRevenue);
        GameManager.Instance._game._finance.Credit += thisMatch.Result.history.Count;

        for (int i = 0; i < team1.Length; i++)
        {
            int fans = team1[i].AddFans + team1[i].addFans_MediaImpression;
            GameManager.Instance._game.GetTeamMember(team1[i].teamMemberId).Followers += fans;
        }

        UITeamMember memberUI = UIManager.Instance.GetUI(UIModelName.TeamMember) as UITeamMember;
        if(null != memberUI && memberUI.gameObject.activeSelf)
            memberUI.Reopen();
    }
}
