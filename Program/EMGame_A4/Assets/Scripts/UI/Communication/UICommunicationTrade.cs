using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UICommunicationTrade : UIBase
{
    public class TradeData
    {
        public int posIndex;
        public CommunicationResourceType type;
        public long money;
        public int exp;
        public List<EMTeamMember.MemberSkillItem> skills = new List<EMTeamMember.MemberSkillItem>();
        public int team1Id;
        public int team2Id;
        public int teamMember1Id;
        public int teamMember2Id;

        public TradeData()
        {

        }

        public TradeData(EMTeamMember member)
        {
            if (member._data.game == EMGameType.FPS)
            {
                this.posIndex = (int)member.FpsPositon[0];
            }
            else if (member._data.game == EMGameType.MOBA)
            {
                this.posIndex = (int)member.MobaPosition;
            }
        }
    }

    public UIClubIcon _clubIcon;
    public Text _nationText;
    public Image _nationBg;
    public UITextEffect _attitudeEffect;

    public UICommunicationTradeItemBase _moneyTemplate, _expTemplate, _skillTemplate,_addTemplate;

    public UICommunicationTradeItemAdd itemAdd_OP;
    public UICommunicationTradeItemAdd itemAdd_Self;
    public UIContentResize _opProposalContent, _selfProposalContent;

    public Button _confirm, _give, _ask, _cancel;

    public UICommunicationPlanItem _interest, _uninterest;

    public UICommunicationTradeRealtion _relation;

    private EMClub _club;
    public EMClub club { get { return _club; } }
    public EMTeam _selfTeam { get; private set; }
    public EMTeam _opTeam { get; private set; }
    private UICenter _center;

    private List<TradeData> _theirTradeList, _mineTradeList;

    public TradeData GetMoneyData(bool self)
    {
        if (self)
            return _mineTradeList.Find((n) => (n.type == CommunicationResourceType.Money));
        else
            return _theirTradeList.Find((n) => (n.type == CommunicationResourceType.Money));
    }

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.text = "word.teamcommunicationtrade";
        _center.ShowTime(false);

        //_confirm, _give, _ask,_cancel
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);

        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);

        _give.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ConfirmGive);

        _ask.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Ask);
    }

    void ShowProposal(bool mine = true, bool their = true)
    {
        if (mine)
        {
            for (int i = _selfProposalContent.transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(_selfProposalContent.transform.GetChild(i).gameObject);
            }

            if (_mineTradeList.Count > 0)
            {
                _mineTradeList.Sort((x, y) => {
                    if (x.type != y.type)
                        return ((int)x.type).CompareTo((int)y.type);
                    else
                        return x.posIndex.CompareTo(y.posIndex);
                    });

                for (int i = 0; i < _mineTradeList.Count; i++)
                {
                    UICommunicationTradeItemBase item = GetTradeItem(_mineTradeList[i].type, _selfProposalContent.transform);
                    item.gameObject.name = i.ToString();
                    item.Show(_mineTradeList[i]);
                }
            }

            itemAdd_Self.Show(_selfTeam,_opTeam, _mineTradeList);

            _selfProposalContent.Init();
        }

        if (their)
        {
            for (int i = _opProposalContent.transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(_opProposalContent.transform.GetChild(i).gameObject);
            }

            if(_theirTradeList.Count > 0)
            {
 
                _mineTradeList.Sort((x, y) => {
                    if (x.type != y.type)
                        return ((int)x.type).CompareTo((int)y.type);
                    else
                        return x.posIndex.CompareTo(y.posIndex);
                });

                for (int i = 0; i < _theirTradeList.Count; i ++)
                {
                    UICommunicationTradeItemBase item = GetTradeItem(_theirTradeList[i].type, _opProposalContent.transform);
                    item.gameObject.name = i.ToString();
                    item.Show(_theirTradeList[i]);
                }
            }

            itemAdd_OP.Show(_opTeam, _selfTeam, _theirTradeList);

            _opProposalContent.Init();
        }
    }
 
    void ShowWords(string content)
    {
        _attitudeEffect._textStr = content;
        _attitudeEffect.ShowTypingEffect();
    }

    /// <summary>
    /// 交易态度
    /// </summary>
    void RefreshAttitude()
    {
        _ask.interactable = _theirTradeList.Count > 0;

        //两倍都喂空
        if(_theirTradeList.Count == 0 && _mineTradeList.Count == 0)
        {
            _confirm.interactable = false;
            _give.interactable = false;
            ShowWords(Language.Instance.GetText("communication.start1"));
            return;
        }

        //赠送AI
        if (_theirTradeList.Count == 0 && _mineTradeList.Count > 0)
        {
            _confirm.interactable = false;
            _give.interactable = true;
            ShowWords(Language.Instance.GetText("communication.agree2"));
            return;
        }

        //判断两边是否为全部同种资源
        bool allSame = true;
        if (_theirTradeList.Count == _mineTradeList.Count)
        {
            for (int i = 0; i < _theirTradeList.Count; i++)
            {
                if(_theirTradeList[i].type != _mineTradeList[i].type)
                {
                    allSame = false;
                    break;
                }
                else if (_theirTradeList[i].type == CommunicationResourceType.Exp && _mineTradeList[i].type == CommunicationResourceType.Exp)
                {
                    if (_theirTradeList[i].posIndex != _mineTradeList[i].posIndex || _theirTradeList[i].exp != _mineTradeList[i].exp)
                    {
                        allSame = false;
                        break;
                    }
                }
                else if (_theirTradeList[i].type == CommunicationResourceType.Skill && _mineTradeList[i].type == CommunicationResourceType.Skill)
                {
                    if (_theirTradeList[i].posIndex != _mineTradeList[i].posIndex || _theirTradeList[i].skills != _mineTradeList[i].skills)
                    {
                        allSame = false;
                        break;
                    }
                }
            }
        }
        else
            allSame = false;

        if (allSame)
        {
            _confirm.interactable = false;
            _give.interactable = false;
            ShowWords(Language.Instance.GetText("communication.disagree2"));
            return;
        }

        //正常交易

        //计算对方价值
        float theirValue = GetTrandeValue(false, _theirTradeList);
        //我方价值
        float mineValue = GetTrandeValue(true, _mineTradeList);

        if (mineValue >= theirValue) //AI同意交易
        {
            _confirm.interactable = true;
            _give.interactable = false;
            ShowWords(Language.Instance.GetText("communication.agree1"));
        }
        else //AI不同意交易
        {
            _confirm.interactable = false;
            _give.interactable = false;
            ShowWords(Language.Instance.GetText("communication.disagree1"));
        }

    }

    UICommunicationTradeItemBase GetTradeItem(CommunicationResourceType type, Transform parent)
    {
        UICommunicationTradeItemBase item;
        if(type == CommunicationResourceType.Money)
            item = Instantiate(_moneyTemplate);
        else if(type == CommunicationResourceType.Exp)
            item = Instantiate(_expTemplate);
        else if(type == CommunicationResourceType.Skill)
            item = Instantiate(_skillTemplate);
        else  
            item = Instantiate(_addTemplate);

        item.transform.SetParent(parent);
        item.transform.localPosition = Vector3.zero;
        item.transform.localScale = Vector3.one;

        return item;
    }

    /// <summary>
    /// 交易价值计算
    /// </summary>
    /// <param name="self"></param>
    /// <param name="tradeList"></param>
    /// <returns></returns>
    float GetTrandeValue(bool self, List<TradeData> tradeList)
    {
        float value = 0;
        LuaManager.CfgCommunicationValue cfgValue = LuaManager.Instance.GetCfgCommunicationValue(_selfTeam.GetCurrentLeague().Const.level);
        foreach (var item in tradeList)
        {
            switch (item.type)
            {
                case CommunicationResourceType.Money:
                    float moneyValue = (float)item.money / cfgValue.money;
                    if (_club.interest[0].type == CommunicationResourceType.Money)
                    {
                        if(self)
                            moneyValue *= LuaManager.Instance.interestedInfluenceBuyingIn;
                        else
                            moneyValue *= LuaManager.Instance.interestedInfluenceSellingOut;
                    }
                    else if (_club.uninterest[0].type == CommunicationResourceType.Money)
                    {
                        if(self)
                            moneyValue *= LuaManager.Instance.uninterestedInfluenceBuyingIn;
                        else
                            moneyValue *= LuaManager.Instance.uninterestedInfluenceSellingOut;
                    }
                    else
                    {
                        if (self)
                            moneyValue *= LuaManager.Instance.commonInfluenceBuyingIn;
                        else
                            moneyValue *= LuaManager.Instance.commonInfluenceSellingOut;
                    }
                    value += moneyValue;
                    break;
                case CommunicationResourceType.Exp:
                    float expValue = (float)item.exp * cfgValue.exp;
                    if (_club.interest[0].type == CommunicationResourceType.Exp && _club.interest[0].index == item.posIndex)
                    {
                        if (self)
                            expValue *= LuaManager.Instance.interestedInfluenceBuyingIn;
                        else
                            expValue *= LuaManager.Instance.interestedInfluenceSellingOut;
                    }
                    else if (_club.uninterest[0].type == CommunicationResourceType.Exp && _club.interest[0].index == item.posIndex)
                    {
                        if (self)
                            expValue *= LuaManager.Instance.uninterestedInfluenceBuyingIn;
                        else
                            expValue *= LuaManager.Instance.uninterestedInfluenceSellingOut;
                    }
                    else
                    {
                        if (self)
                            expValue *= LuaManager.Instance.commonInfluenceBuyingIn;
                        else
                            expValue *= LuaManager.Instance.commonInfluenceSellingOut;
                    }
                    value += expValue;
                    break;
                case CommunicationResourceType.Skill:
                    foreach (var skill in item.skills)
                    {
                        bool isHeroSkill = skill.type == EMMobaUnderstandType.HeroSpecified || skill.type == EMMobaUnderstandType.HeroCharacter;
                        float singleValue = isHeroSkill ? cfgValue.heroSkill[skill.level - 1] : cfgValue.otherSkill;

                        float num = 1;
                        if (self)
                            num = LuaManager.Instance.commonInfluenceBuyingIn;
                        else
                            num = LuaManager.Instance.commonInfluenceSellingOut;

                        if (_club.interest[0].type == CommunicationResourceType.Skill)
                        {
                            string[] param = _club.interest[0].param.Split('_');
                            if ((isHeroSkill && param.Length > 1 && skill.type.ToString() == param[0] && skill.param == param[1]) ||
                                (!isHeroSkill && skill.type.ToString() == param[0]))
                            {
                                if (self)
                                    num = LuaManager.Instance.interestedInfluenceBuyingIn;
                                else
                                    num = LuaManager.Instance.interestedInfluenceSellingOut;
                            }
                        }

                        if (_club.uninterest[0].type == CommunicationResourceType.Skill)
                        {
                            string[] param = _club.uninterest[0].param.Split('_');
                            if ((isHeroSkill && param.Length > 1 && skill.type.ToString() == param[0] && skill.param == param[1]) ||
                                (!isHeroSkill && skill.type.ToString() == param[0]))
                            {
                                if (self)
                                    num = LuaManager.Instance.uninterestedInfluenceBuyingIn;
                                else
                                    num = LuaManager.Instance.uninterestedInfluenceSellingOut;
                            }
                        }

                        value += singleValue * num;
                    }
                    break;
            }
        }

        return value;
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationTrade, UIManager.CanvasType.normal);
    }

    void ConfirmGive()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "word.teamcommunicationtrade", "sent.teamcommunicationtradegive", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnGiveComplete));
    }

    void Ask()
    {
        if (_theirTradeList.Count <= 0)
            return;

        //计算对方价值
        float theirValue = GetTrandeValue(false, _theirTradeList);
        //我方价值
        float mineValue = GetTrandeValue(true, _mineTradeList);

        if (theirValue <= mineValue)
            return;

        //玩家全部身家
        List<TradeData> allList = new List<TradeData>();
        //money
        TradeData moneyData = new TradeData();
        moneyData.type = CommunicationResourceType.Money;
        moneyData.money = GameManager.Instance._game._finance.CirculatingFund;
        allList.Add(moneyData);
        
        foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
            //exp
            for (int i = 0; i < member.experienceCurrent; i++)
            {
                TradeData expData = new TradeData(member);
                expData.type = CommunicationResourceType.Exp;
                expData.team1Id = _selfTeam._data.id;
                expData.teamMember1Id = member._data.id;
                expData.team2Id = _opTeam._data.id;
                expData.teamMember2Id = _opTeam._data.members[expData.posIndex];
                expData.exp = 1;
                allList.Add(expData);
            }
            //skill
            foreach (var item in member.skillItems)
            {
                TradeData skillData = new TradeData(member);
                skillData.type = CommunicationResourceType.Skill;
                skillData.team1Id = _selfTeam._data.id;
                skillData.teamMember1Id = member._data.id;
                skillData.team2Id = _opTeam._data.id;
                skillData.teamMember2Id = _opTeam._data.members[skillData.posIndex];
                skillData.skills = new List<EMTeamMember.MemberSkillItem>();
                skillData.skills.Add(new EMTeamMember.MemberSkillItem(item.type, item.level, item.param));
                allList.Add(skillData);
            }
        }

        float allValue = GetTrandeValue(true, allList);
        if(allValue < theirValue)
        {
            ShowWords(Language.Instance.GetText("communication.askdisagree1"));
            return;
        }

        allList.RemoveAt(0);

        CommunicationResourceType inType = _club.interest[0].type;
        int inPos = _club.interest[0].index;
        string[] inParam = null;
        if (inType == CommunicationResourceType.Skill)
            inParam = _club.interest[0].param.Split('_');

        CommunicationResourceType unType = _club.uninterest[0].type;
        int unPos = _club.uninterest[0].index;
        string[] unParam = null;
        if (unType == CommunicationResourceType.Skill)
            unParam = _club.uninterest[0].param.Split('_');

        allList.Sort((y , x) =>
        {
            if (inType == CommunicationResourceType.Exp && x.type == inType && x.posIndex == inPos)
                return 1;
            else if (inType == CommunicationResourceType.Exp && y.type == inType && y.posIndex == inPos)
                return -1;

            if (inType == CommunicationResourceType.Skill && x.type == inType && x.posIndex == inPos && x.skills[0].type.ToString() == inParam[0])
            {
                if (x.skills[0].IsHeroUnderstand)
                {
                    if (x.skills[0].param == inParam[1])
                        return 1;
                }
                else
                    return 1;
            }
            else if (inType == CommunicationResourceType.Skill && y.type == inType && y.posIndex == inPos && y.skills[0].type.ToString() == inParam[0])
            {
                if (y.skills[0].IsHeroUnderstand)
                {
                    if (y.skills[0].param == inParam[1])
                        return -1;
                }
                else
                    return -1;
            }

            if (unType == CommunicationResourceType.Exp && x.type == unType && x.posIndex == unPos)
                return -1;
            else if (unType == CommunicationResourceType.Exp && y.type == unType && y.posIndex == unPos)
                return 1;

            if (unType == CommunicationResourceType.Skill && x.type == unType && x.posIndex == unPos && x.skills[0].type.ToString() == unParam[0])
            {
                if (x.skills[0].IsHeroUnderstand)
                {
                    if (x.skills[0].param == unParam[1])
                        return -1;
                }
                else
                    return -1;
            }
            else if (unType == CommunicationResourceType.Skill && y.type == unType && y.posIndex == unPos && y.skills[0].type.ToString() == unParam[0])
            {
                if (y.skills[0].IsHeroUnderstand)
                {
                    if (y.skills[0].param == unParam[1])
                        return 1;
                }
                else
                    return 1;
            }

            return 0;
        });

        bool done = false;
        List<TradeData> finalList = new List<TradeData>();
        for (int i = 0; i < allList.Count; i++)
        {
            finalList.Add(allList[i]);
            if (GetTrandeValue(true, finalList) >= theirValue)
            {
                done = true;
                break;
            }
        }

        if(!done)
        {
            float currentValue = GetTrandeValue(true, finalList);
            long money = 0;
            for (int i = 0; i < GameManager.Instance._game._finance.CirculatingFund; i += 10000)
            {
                List<TradeData> moneyList = new List<TradeData>();
                money += 10000;
                TradeData newData = new TradeData();
                newData.type = CommunicationResourceType.Money;
                newData.money = money;
                moneyList.Add(newData);
                if (GetTrandeValue(true, moneyList) + currentValue >= theirValue)
                {
                    done = true;

                    TradeData lastData = new TradeData();
                    lastData.type = CommunicationResourceType.Money;
                    lastData.money = money;
                    lastData.team1Id = _selfTeam._data.id;
                    finalList.Add(lastData);

                    break;
                }
            }
        }

        if(done)
        {
            //合并同类项
            for (int i = finalList.Count - 1; i > 0; i--)
            {
                for (int j = i - 1; j >= 0; j--)
                {
                    if (finalList[i].type == finalList[j].type && finalList[i].posIndex == finalList[j].posIndex)
                    {
                        if (finalList[i].type == CommunicationResourceType.Exp)
                        {
                            finalList[j].exp += finalList[i].exp;
                            finalList.RemoveAt(i);
                            break;
                        }
                        else if(finalList[i].type == CommunicationResourceType.Skill)
                        {
                            finalList[j].skills.AddRange(finalList[i].skills);
                            finalList.RemoveAt(i);
                            break;
                        }
                    }
                }
            }

            _mineTradeList = finalList;
            ShowProposal();
            RefreshAttitude();
        }
    }

    void Confirm()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "word.teamcommunicationtrade", "sent.teamcommunicationtrade", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnTradeComplete));
    }

    void OnGiveComplete(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            float raltionBefore = _club.relationData.relationValue;

            //向AI赠送其感兴趣的资源会涨关系
            int relationValue = 0;
            if (_theirTradeList.Count == 0)
            {
                TradeData data = _mineTradeList.Find((n) => (null != _club.interest.Find((m) => (m.type == n.type && m.index == n.posIndex))));
                if (null != data)
                {
                    LuaManager.CfgCommunicationValue cfgValue = LuaManager.Instance.GetCfgCommunicationValue(_selfTeam.GetCurrentLeague().Const.level);
                    if (data.type == CommunicationResourceType.Money)
                        relationValue = cfgValue.money * (int)data.money;
                    else if (data.type == CommunicationResourceType.Exp)
                        relationValue = cfgValue.exp * data.exp;
                    else if (data.type == CommunicationResourceType.Skill)
                    {
                        List<string> interestedSkillItemType = new List<string>();
                        List<string> interestedSkillItemParam = new List<string>();

                        foreach (var item in _club.interest)
                        {
                            if (item.type == CommunicationResourceType.Skill)
                            {
                                string[] result = item.param.Split('_');
                                interestedSkillItemType.Add(result[0]);
                                if (result.Length > 1)
                                    interestedSkillItemParam.Add(result[1]);
                                else
                                    interestedSkillItemParam.Add(null);
                            }
                        }

                        foreach (var item in data.skills)
                        {
                            for (int i = 0; i < interestedSkillItemType.Count; i++)
                            {
                                if (item.type.ToString() == interestedSkillItemType[i] && item.param == interestedSkillItemParam[i])
                                {
                                    relationValue += (item.type == EMMobaUnderstandType.HeroCharacter || item.type == EMMobaUnderstandType.HeroSpecified) ? cfgValue.heroSkill[item.level - 1] : cfgValue.otherSkill;
                                }
                            }
                        }
                    }

                    _club.relationData.AddRelationValue(relationValue * LuaManager.Instance.relationValueAddByTrading);
                }
            }
            //但是与AI敌对的俱乐部的关系会下降
            if (relationValue > 0)
            {
                foreach (var team in _selfTeam.GetCurrentLeague().GetCurrentSeason()._teams)
                {
                    if (team != _selfTeam._data.id && team != _opTeam._data.id)
                    {
                        EMClub club = GameManager.Instance._game.GetTeam(team).GetClub();
                        if (club.relationData.GetRelationState(club, _club) == ClubRelation.RelationState.Oppositional)
                        {
                            club.relationData.AddRelationValue(LuaManager.Instance.relationValueReduceByTradingWithOp * relationValue);
                        }
                    }
                }
            }

            UIManager.Instance.RefreshActiveUI();

            float relationAfter = _club.relationData.relationValue;

            _relation.Show(_club._data.name, raltionBefore, relationAfter);
        }
    }

    public void OnTradeComplete(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            //TODO 暂定瞬时完成，考虑是否做成延时完成资源交换
            foreach (var item in _theirTradeList)
            {
                if(item.type == CommunicationResourceType.Money)
                {
                    _club.communicationMoney -= item.money;
                    if (_club.communicationMoney < 0)
                        _club.communicationMoney = 0;
                    GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.COMMUNICATION.TRADE", item.money, TransactionItem.IncomeType.TradeIn);
                }
                else if(item.type == CommunicationResourceType.Exp)
                {
                    GameManager.Instance._game.GetTeamMember(item.teamMember1Id).AddExperience(-item.exp);
                    GameManager.Instance._game.GetTeamMember(item.teamMember2Id).AddExperience(item.exp);
                }
                else if(item.type == CommunicationResourceType.Skill)
                {
                    EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(item.teamMember1Id);
                    EMTeamMember member2 = GameManager.Instance._game.GetTeamMember(item.teamMember2Id);
                    foreach (var skill in item.skills)
                    {
                        member1.CostSkillUnderstanding(skill.type, skill.level, skill.param);
                        member2.AddSkillUnderstanding(skill.type, skill.level, skill.param);
                    }
                }
            }

            foreach (var item in _mineTradeList)
            {
                if (item.type == CommunicationResourceType.Money)
                {
                    _club.communicationMoney += item.money;
                    GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.COMMUNICATION.TRADE", -item.money, TransactionItem.ExpensesType.TradeCosts);
                }
                else if (item.type == CommunicationResourceType.Exp)
                {
                    GameManager.Instance._game.GetTeamMember(item.teamMember1Id).AddExperience(-item.exp);
                    GameManager.Instance._game.GetTeamMember(item.teamMember2Id).AddExperience(item.exp);
                }
                else if (item.type == CommunicationResourceType.Skill)
                {
                    EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(item.teamMember1Id);
                    EMTeamMember member2 = GameManager.Instance._game.GetTeamMember(item.teamMember2Id);
                    foreach (var skill in item.skills)
                    {
                        member1.CostSkillUnderstanding(skill.type, skill.level, skill.param);
                        member2.AddSkillUnderstanding(skill.type, skill.level, skill.param);
                    }
                }
            }

            //赠送不减商谈次数
            if (_theirTradeList.Count != 0)
                GameManager.Instance._game.CostCommunicationTradeTimes();

            UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationTrade, UIManager.CanvasType.normal);

            UIManager.Instance.RefreshActiveUI();
        }

    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _club = argument[0] as EMClub;

        if (_club.interest.Count > 0)
            _interest.Show(_club.interest[0]);
        if (_club.uninterest.Count > 0)
            _uninterest.Show(_club.uninterest[0]);

        _selfTeam = GameManager.Instance._game.GetPlayerTeam();
        foreach (var item in _club._data.teams)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(item);
            if (null != team && team._data.game == _selfTeam._data.game)
                _opTeam = team;
        }

        if (null != _clubIcon)
            _clubIcon.ShowIcon(_club);
        if (null != _nationText)
            _nationText.text = LuaManager.Instance.GetTable("CfgNation." + _club._data.nation.ToString())["name"].ToString();
        if (null != _nationBg)
            _nationBg.sprite = ResourceManager.FindSprite("UI/nation", _club._data.nation.ToString());

        _theirTradeList = new List<TradeData>();
        _mineTradeList = new List<TradeData>();

        ShowProposal();

        RefreshAttitude();

        Utility.SetActive(_relation.gameObject, false);
    }

    public void AddToTradeList(TradeData data)
    {
        EMTeam team = GameManager.Instance._game.GetTeam(data.team1Id);
        bool isSelf = false;
        if(team.IsPlayerTeam())
        {
            isSelf = true;
        }

        List<TradeData> target = isSelf ? _mineTradeList : _theirTradeList;

        if (data.type == CommunicationResourceType.Money && null != target.Find((n) => (n.type == CommunicationResourceType.Money)))
        {
            if (data.money > 0)
                target.Find((n) => (n.type == CommunicationResourceType.Money)).money = data.money;
            else
            {
                target.Remove(target.Find((n) => (n.type == CommunicationResourceType.Money)));
                ShowProposal(isSelf, !isSelf);
                RefreshAttitude();
                return;
            }
        }
        else if (data.type == CommunicationResourceType.Money && null == target.Find((n) => (n.type == CommunicationResourceType.Money)) && data.money == 0)
        {
            return;
        }
        //else if (data.type == CommunicationResourceType.Exp && null != target.Find((n) => (n.type == CommunicationResourceType.Exp && n.teamMember1Id == data.teamMember1Id)))
        //{
        //    TradeData finddata = target.Find((n) => (n.type == CommunicationResourceType.Exp && n.teamMember1Id == data.teamMember1Id));

        //    finddata.exp = data.exp;
        //    finddata.teamMember2Id = data.teamMember2Id;
        //}
        //else if (data.type == CommunicationResourceType.Skill && null != target.Find((n) => (n.type == CommunicationResourceType.Skill && n.teamMember1Id == data.teamMember1Id && n.teamMember2Id == data.teamMember2Id)))
        //{
        //    TradeData finddata = target.Find((n) => (n.type == CommunicationResourceType.Skill && n.index == data.index));
        //    finddata.skills = data.skills;
        //}
        else
            target.Add(data);

        ShowProposal(isSelf, !isSelf);

        RefreshAttitude();
    }

    public void RemoveFromTradeList(GameObject target)
    {
        UICommunicationTradeItemBase item = target.GetComponent<UICommunicationTradeItemBase>();

        EMTeam team = GameManager.Instance._game.GetTeam(item._data.team1Id);
        bool isSelf = false;
        if (team.IsPlayerTeam())
        {
            isSelf = true;
        }

        int index = int.Parse(target.name);
       
        if (isSelf)
        {
            if (index < _mineTradeList.Count)
                _mineTradeList.RemoveAt(index);
        }
        else
        {
            if (index < _theirTradeList.Count)
                _theirTradeList.RemoveAt(index);
        }

        ShowProposal(isSelf, !isSelf);
        RefreshAttitude();
    }
 
    void OnEnable()
    {
        _attitudeEffect.ShowTypingEffect();
    }
}
