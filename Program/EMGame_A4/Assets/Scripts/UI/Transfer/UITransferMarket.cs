using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;
using System.Linq;

public class UITransferMarket : MonoBehaviour
{
    protected List<EMTeamMember> _members;
    protected List<EMTeamMember> _resultMembers;

    #region FILTER
    public Button _conditions;
    public GameObject _conditionsListParent;
    public UIScrollViewLayoutGroup _conditionsList;
    protected List<string> _conditionsTypes;

    public Button _attributes;
    public GameObject _attributesListParent;
    public UIScrollViewLayoutGroup _attributesList;
    protected List<string> _attributesName;

    public UIScrollViewLayoutGroup _filterScrollView;
    public Button _resetFilter;
    public Button _btnSearch;
    #endregion


    #region Research Result
    public Text _totalPlayer;
    public Toggle _transferCenter;
    public Toggle _allMember;
    public Toggle _favouritesMember;

    public UIScrollView2 _membersScrollView;
    public RectTransform _titleButton;
    protected List<Button> _titleButtonList;
    protected Button _currentBtnTitle;
    protected bool _bAscending;
    public Color[] _bgColor;
    public Text _noMembersText;
    #endregion

    private bool _inited = false;

    private DateTime _refreshPlayerValueData = new DateTime(1970,1,1);

    void Init()
    {
        _inited = true;

        _membersScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnMemberItemUpdate));

        _resetFilter.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickResetFilter);
        _conditions.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCondition);
        _attributes.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAttribute);
        _btnSearch.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickSearch);

        EventTriggerListener.Get(_conditionsList.gameObject).onExit = OnExitConditionList;
        EventTriggerListener.Get(_attributesList.gameObject).onExit = OnExitAttributesList;

        _titleButtonList = new List<Button>();
        for (int i = 0; i < _titleButton.transform.childCount; i++)
        {
            Button t = _titleButton.transform.GetChild(i).GetComponent<Button>();
            t.transform.GetChild(0).gameObject.SetActive(false);
            _titleButtonList.Add(t);
            t.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickResultTitle(t.gameObject); });
        }
    }
 
    void OnToggleTransferCenter(bool value)
    {
        if (value)
            OnClickSearch();
    }

    void OnToggleAllMember(bool value)
    {
        if (value)
            OnClickSearch();
    }

    void OnToggleFavouritesMember(bool value)
    {
        if (value)
            OnClickSearch();
    }

    void OnClickResultTitle(GameObject obj)
    {
        string type = obj.name;
        _currentBtnTitle = obj.GetComponent<Button>();

        if (SortResult(type))
        {
            foreach(var b in _titleButtonList)
            {
                b.transform.GetChild(0).gameObject.SetActive(false);
                if(b.gameObject==obj)
                {
                    b.transform.GetChild(0).gameObject.SetActive(true);

                    if (_bAscending)
                        b.transform.GetChild(0).localEulerAngles = new Vector3(0, 0, 90);
                    else b.transform.GetChild(0).localEulerAngles = new Vector3(0, 0, -90);
                }
            }
            _bAscending = !_bAscending;
        }
    }


    #region Filter Item

    bool OnFilterItemUpdate(int index, GameObject item)
    {

        if (index >= GameManager.Instance._game._transferManager._filterDataList.Count)
            return false;

        item.GetComponent<UITransferMarketFilterItem>().OnMoveDownUp = OnFilterItemMoveDownUp;
        item.GetComponent<UITransferMarketFilterItem>().OnDelete = OnClickFilterItemDelete;
        item.GetComponent<UITransferMarketFilterItem>().Show(index, GameManager.Instance._game._transferManager._filterDataList[index]);
        item.GetComponent<UITransferMarketFilterItem>().OnSelect = OnFilterItemSelect;
        return true;
    }

    void OnFilterItemSelect()
    {
        _filterScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFilterItemUpdate),GameManager.Instance._game._transferManager._filterDataList.Count);

    }

    void OnFilterItemMoveDownUp(int index1, int index2)
    {
        MarketFilterData d1 = GameManager.Instance._game._transferManager._filterDataList[index1];
        MarketFilterData d2 = GameManager.Instance._game._transferManager._filterDataList[index2];
        GameManager.Instance._game._transferManager._filterDataList[index1] = d2;
        GameManager.Instance._game._transferManager._filterDataList[index2] = d1;
        _filterScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFilterItemUpdate), GameManager.Instance._game._transferManager._filterDataList.Count);
    }

    void OnClickFilterItemDelete()
    {
        _filterScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFilterItemUpdate), GameManager.Instance._game._transferManager._filterDataList.Count);
    }

    #endregion

    #region Rearch
    void OnClickSearch()
    {
        ShowSearchResualt();
    }

    public void ShowSearchResualt()
    {
        if (null == _members)
            return;

        IEnumerable<EMTeamMember> result = _members.Where(n => n._data.game == GameManager.Instance._game.GetPlayerTeam()._data.game);

        if (_refreshPlayerValueData != GameManager.Instance._game.CurrentDate)
        {
            foreach (var m in result)
            {
                m._playerValueTemp = m.Knowledge == 1? m.PlayerValue : 0;
            }
            _refreshPlayerValueData = GameManager.Instance._game.CurrentDate;
        }

        if (_favouritesMember.isOn)
        {
            result = result.Where(n => n.follow);
        }

        //if (_officalMember.isOn)
        //{
        //    int gameType = (int)GameManager.Instance._game.GetPlayerTeam()._data.game;
        //    int playerlevel = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
        //    int poolIndex = gameType * 1000 + playerlevel;
        //    //result = result.Where(n => (n.IsFreeAgent() ||  n.IsListing()) && n.GetLeagueLevel() == playerlevel);
        //    result = result.Where(n => n._bySeeked && GameManager.Instance._game._transferManager._transferPool[poolIndex].Contains(n._data.id) && n.IsFreeAgent());
        //}

        if (_transferCenter.isOn)
        {
            int gameType = (int)GameManager.Instance._game.GetPlayerTeam()._data.game;
            int playerlevel = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
            int poolIndex = gameType * 1000 + playerlevel;
            result = result.Where(n => GameManager.Instance._game._transferManager._transferPool[poolIndex].Contains(n._data.id) && !n.IsFreeAgent());
        }

        bool first = true;
        IEnumerable<EMTeamMember> result1 = result;

        for (int i = 0; i < GameManager.Instance._game._transferManager._filterDataList.Count; i++)
        {
            MarketFilterData filterData = GameManager.Instance._game._transferManager._filterDataList[i];
            if (!filterData.bSelected)
                continue;

            if (first || filterData.operationAndOr == 0)//And
            {
                if (filterData.filterType == FilterType.Age)
                {
                    result1 = GetAgeFilter(result1, filterData);
                }
                else if (filterData.filterType == FilterType.Nationality)
                {
                    result1 = GetNationalityFilter(result1, filterData);
                }
                else if (filterData.filterType == FilterType.Position)
                {
                    result1 = GetPositionFilter(result1, filterData);
                }
                else if (filterData.filterType == FilterType.PlayerValue)
                {
                    result1 = GetValueFilter(result1, filterData);
                }
                else if (filterData.filterType == FilterType.League)
                {
                    result1 = GetLeagueFilter(result1, filterData);
                }
                else if (filterData.filterType == FilterType.ContractStatus)
                {
                    result1 = GetContractStatusFilter(result1, filterData);
                }
#if UNITY_EDITOR
                else if (filterData.filterType == FilterType.PlayerName)
                {
                    result1 = GetPlayerNameFilter(result1, filterData);
                }
                else if (filterData.filterType == FilterType.PlayerId)
                {
                    result1 = GetPlayerIdFilter(result1, filterData);
                }
#endif
                else if (filterData.filterType == FilterType.Attribute)
                {
                    result1 = GetAttributeFilter(result1, filterData);
                }
            }

            first = false;

            while (i + 1 < GameManager.Instance._game._transferManager._filterDataList.Count && GameManager.Instance._game._transferManager._filterDataList[i + 1].operationAndOr == 1)
            {
                IEnumerable<EMTeamMember> result2 = result1;
                filterData = GameManager.Instance._game._transferManager._filterDataList[i + 1];

                if (!GameManager.Instance._game._transferManager._filterDataList[i + 1].bSelected)
                {
                    i++;
                    continue;
                }

                if (filterData.filterType == FilterType.Age)
                {
                    result2 = GetAgeFilter(result, filterData);
                }
                else if (filterData.filterType == FilterType.Nationality)
                {
                    result2 = GetNationalityFilter(result, filterData);
                }
                else if (filterData.filterType == FilterType.Position)
                {
                    result2 = GetPositionFilter(result, filterData);
                }
                else if (filterData.filterType == FilterType.PlayerValue)
                {
                    result2 = GetValueFilter(result, filterData);
                }
                else if (filterData.filterType == FilterType.League)
                {
                    result2 = GetLeagueFilter(result, filterData);
                }
                else if (filterData.filterType == FilterType.ContractStatus)
                {
                    result2 = GetContractStatusFilter(result, filterData);
                }
#if UNITY_EDITOR
                else if (filterData.filterType == FilterType.PlayerName)
                {
                    result1 = GetPlayerNameFilter(result1, filterData);
                }
                else if (filterData.filterType == FilterType.PlayerId)
                {
                    result1 = GetPlayerIdFilter(result1, filterData);
                }
#endif
                else if (filterData.filterType == FilterType.Attribute)
                {
                    result2 = GetAttributeFilter(result, filterData);
                }

                result1 = result1.Union(result2);
                i++;
            }
        }

        if (result != null)
        {
            _resultMembers = result1.ToList<EMTeamMember>();
        }

        if(!GameManager.Instance._game.IsInTransferDate(GameManager.Instance._game.CurrentDate.DayOfYear)&& _transferCenter.isOn)
        {
           _noMembersText.ShowText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.NOT_TRANSFERDATE");
           
        }
        else
        {
            _noMembersText.ShowText(_resultMembers.Count == 0 ? "STRINGS.UI.TRANSFER.TRANSFER_MARKET.NOMEMBERS" : "");
        }

        _membersScrollView.Reload(_resultMembers.Count);

        string txt = Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.SEARCHRESULT_PLAYERCOUNT");
        txt = string.Format(txt, _resultMembers.Count.ToString());
        _totalPlayer.ShowText(txt);

        OnClickResultTitle(_currentBtnTitle.gameObject);
    }

    IEnumerable<EMTeamMember> GetAgeFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;
        FilterNumberType filterOperateType = (FilterNumberType)filterData.filterOperateType;
        if (filterOperateType == FilterNumberType.Is)
        {
            int param = int.Parse(filterData.parameterList[0]);
            result1 = result.Where(n => n.Age == param);
        }
        else if (filterOperateType == FilterNumberType.IsNot)
        {
            int param = int.Parse(filterData.parameterList[0]);
            result1 = result.Where(n => n.Age != param);
        }
        else if (filterOperateType == FilterNumberType.IsAtLeast)
        {
            int param = int.Parse(filterData.parameterList[0]);
            result1 = result.Where(n => n.Age >= param);
        }
        else if (filterOperateType == FilterNumberType.IsAtMost)
        {
            int param = int.Parse(filterData.parameterList[1]);
            result1 = result.Where(n => n.Age <= param);
        }
        else if (filterOperateType == FilterNumberType.IsBetween)
        {
            int param0 = int.Parse(filterData.parameterList[0]);
            int param1 = int.Parse(filterData.parameterList[1]);
            result1 = result.Where(n => n.Age >= param0 && n.Age <= param1);
        }
        else if (filterOperateType == FilterNumberType.IsNotBetween)
        {
            int param0 = int.Parse(filterData.parameterList[0]);
            int param1 = int.Parse(filterData.parameterList[1]);
            result1 = result.Where(n => !(n.Age >= param0 && n.Age <= param1));
        }
        return result1;
    }

    IEnumerable<EMTeamMember> GetNationalityFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;
        FilteIsNotType filterOperateType = (FilteIsNotType)filterData.filterOperateType;

        int regionIndex = int.Parse(filterData.parameterList[1]);

        EMNation na = LuaManager.Instance._nations[int.Parse(filterData.parameterList[0])];
        LuaManager.CfgNationData data = LuaManager.Instance.GetNationData(na);
        string[] regions = data.region.Split(',');


        if (filterOperateType == FilteIsNotType.Is && regionIndex==0)
        {
            result1 = result.Where(n => n._data.nation == data.nation);
        }
        else if (filterOperateType == FilteIsNotType.IsNot && regionIndex == 0)
        {
            result1 = result.Where(n => n._data.nation != data.nation);
        }
        else if (filterOperateType == FilteIsNotType.Is && regionIndex > 0)
        {
            result1 = result.Where(n => n._data.nation == data.nation && n._data.region == regions[regionIndex-1]);
        }
        else if (filterOperateType == FilteIsNotType.IsNot && regionIndex > 0)
        {
            result1 = result.Where(n => !(n._data.nation != data.nation && n._data.region == regions[regionIndex - 1]));
        }

        return result1;
    }

    IEnumerable<EMTeamMember> GetAttributeFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;

        FilterAttributeType filterOperateType = (FilterAttributeType)filterData.filterOperateType;
        int attributeIndex = filterData.attribute - 1;
        if (filterOperateType == FilterAttributeType.IsAtLeast)
        {
            int param = int.Parse(filterData.parameterList[0]);
            result1 = result.Where(n => n._data.abilityNew[attributeIndex] >= param);
        }
        else if (filterOperateType == FilterAttributeType.IsAtMost)
        {
            int param = int.Parse(filterData.parameterList[1]);
            result1 = result.Where(n => n._data.abilityNew[attributeIndex] <= param);
        }
        else if (filterOperateType == FilterAttributeType.IsBetween)
        {
            int param0 = int.Parse(filterData.parameterList[0]);
            int param1 = int.Parse(filterData.parameterList[1]);
            result1 = result.Where(n => n._data.abilityNew[attributeIndex] >= param0 && n._data.abilityNew[attributeIndex] <= param1);
        }
        else if (filterOperateType == FilterAttributeType.IsNotBetween)
        {
            int param0 = int.Parse(filterData.parameterList[0]);
            int param1 = int.Parse(filterData.parameterList[1]);
            result1 = result.Where(n => !(n._data.abilityNew[attributeIndex] >= param0 && n._data.abilityNew[attributeIndex] <= param1));
        }

        return result1;
    }

    IEnumerable<EMTeamMember> GetPositionFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;

        FilteIsNotType filterOperateType = (FilteIsNotType)filterData.filterOperateType;

        string pos = "";

        if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
        {
            EMGamePositionFPS p = (EMGamePositionFPS)int.Parse(filterData.parameterList[0]);
            pos = p.ToString();
        }
        else
        {
            EMGamePositionMoba p = (EMGamePositionMoba)int.Parse(filterData.parameterList[0]);
            pos = p.ToString();
        }

        if (filterOperateType == FilteIsNotType.Is)
        {
            result1 = result.Where(n => n._data.position.Contains(pos));
        }
        else if (filterOperateType == FilteIsNotType.IsNot)
        {
            result1 = result.Where(n => !n._data.position.Contains(pos));
        }

        return result1;
    }

    IEnumerable<EMTeamMember> GetValueFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;

        FilterAttributeType filterOperateType = (FilterAttributeType)filterData.filterOperateType;

        if (filterOperateType == FilterAttributeType.IsAtLeast)
        {
            long param = Utility.GetMoneyInDollars(long.Parse(filterData.parameterList[0]));
            result1 = result.Where(n => n._playerValueTemp >= param);
        }
        else if (filterOperateType == FilterAttributeType.IsAtMost)
        {
            long param = Utility.GetMoneyInDollars(long.Parse(filterData.parameterList[1]));
            result1 = result.Where(n => n._playerValueTemp <= param);
        }
        else if (filterOperateType == FilterAttributeType.IsBetween)
        {
            long param0 = Utility.GetMoneyInDollars(long.Parse(filterData.parameterList[0]));
            long param1 = Utility.GetMoneyInDollars(long.Parse(filterData.parameterList[1]));
            result1 = result.Where(n => n._playerValueTemp >= param0 && n._playerValueTemp <= param1);
        }
        else if (filterOperateType == FilterAttributeType.IsNotBetween)
        {
            long param0 = Utility.GetMoneyInDollars(long.Parse(filterData.parameterList[0]));
            long param1 = Utility.GetMoneyInDollars(long.Parse(filterData.parameterList[1]));
            result1 = result.Where(n => !(n._playerValueTemp >= param0 && n._playerValueTemp <= param1));
        }

        return result1;
    }

    IEnumerable<EMTeamMember> GetLeagueFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;

        FilteIsNotType filterOperateType = (FilteIsNotType)filterData.filterOperateType;

        string leagueName = filterData.parameterList[0];

        if (filterOperateType == FilteIsNotType.Is)
        {
            result1 = result.Where(n => GameManager.Instance._game.GetTeamMember(n._data.id).GetTeam()!=null &&  Language.Instance.GetText(GameManager.Instance._game.GetTeamMember(n._data.id).GetTeam().GetCurrentLeague().Const.name) == leagueName);
        }
        else if (filterOperateType == FilteIsNotType.IsNot)
        {
            result1 = result.Where(n => GameManager.Instance._game.GetTeamMember(n._data.id).GetTeam() != null && !(Language.Instance.GetText(GameManager.Instance._game.GetTeamMember(n._data.id).GetTeam().GetCurrentLeague().Const.name) == leagueName));
        }
 
        return result1;
    }

    IEnumerable<EMTeamMember> GetContractStatusFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;

        FilteIsNotType filterOperateType = (FilteIsNotType)filterData.filterOperateType;

        ContractStatus conStatus =  (ContractStatus)int.Parse(filterData.parameterList[0]);

        if (filterOperateType == FilteIsNotType.Is)
        {
            result1 = result.Where(n => GameManager.Instance._game.GetTeamMember(n._data.id).ContractStatus == conStatus);
        }
        else if (filterOperateType == FilteIsNotType.IsNot)
        {
            if(conStatus == ContractStatus.FreeAgent || conStatus == ContractStatus.Listing)
                result1 = result.Where(n => !(GameManager.Instance._game.GetTeamMember(n._data.id).ContractStatus == conStatus));
            else if (conStatus == ContractStatus.NoFreeAgent)
                result1 = result.Where(n => (GameManager.Instance._game.GetTeamMember(n._data.id).ContractStatus == ContractStatus.FreeAgent || GameManager.Instance._game.GetTeamMember(n._data.id).ContractStatus == ContractStatus.Listing));
        }

        return result1;
    }

    IEnumerable<EMTeamMember> GetPlayerNameFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;

        FilteIsNotType filterOperateType = (FilteIsNotType)filterData.filterOperateType;

        string name = filterData.parameterList[0];
        if (filterOperateType == FilteIsNotType.Is)
        {
            result1 = result.Where(n => n._data.fullname.Contains(name));
        }
        else if (filterOperateType == FilteIsNotType.IsNot)
        {
            result1 = result.Where(n => !n._data.fullname.Contains(name));
        }
        return result1;
    }

    IEnumerable<EMTeamMember> GetPlayerIdFilter(IEnumerable<EMTeamMember> result, MarketFilterData filterData)
    {
        IEnumerable<EMTeamMember> result1 = result;

        FilteIsNotType filterOperateType = (FilteIsNotType)filterData.filterOperateType;

        int id = int.Parse(filterData.parameterList[0]);
        if (filterOperateType == FilteIsNotType.Is)
        {
            result1 = result.Where(n => n._data.id == id);
        }
        else if (filterOperateType == FilteIsNotType.IsNot)
        {
            result1 = result.Where(n => n._data.id != id);
        }
        return result1;
    }
 
    void OnClickResetFilter()
    {
        GameManager.Instance._game._transferManager._filterDataList = new List<MarketFilterData>();
        _filterScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFilterItemUpdate), GameManager.Instance._game._transferManager._filterDataList.Count);
        OnClickSearch();
    }

    #endregion

    #region Condition Filter
    void OnClickCondition()
    {
        _conditionsListParent.gameObject.SetActive(true);
        _attributesListParent.gameObject.SetActive(false);
    }

    void OnExitConditionList(GameObject obj)
    {
        _conditionsListParent.gameObject.SetActive(false);
    }

    bool OnConditionItem(int index,GameObject obj)
    {

        if (index >= _conditionsTypes.Count)
            return false;

        obj.GetComponent<Button>().onClick.RemoveAllListeners();
        obj.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickContitionItem(obj); });
        obj.name = _conditionsTypes[index].ToString();
        obj.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.FILTERTYPE_" + _conditionsTypes[index].ToUpper());
        return true;
    }

    void OnClickContitionItem(GameObject obj)
    {
        _conditionsListParent.gameObject.SetActive(false);

        FilterType type = (FilterType)Enum.Parse(typeof(FilterType), obj.name);

        MarketFilterData data = new MarketFilterData(type);
        GameManager.Instance._game._transferManager._filterDataList.Add(data);

        _filterScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFilterItemUpdate), GameManager.Instance._game._transferManager._filterDataList.Count);

    }
    #endregion

    #region Attributes Filter
    void OnClickAttribute()
    {
        _attributesListParent.gameObject.SetActive(true);
        _conditionsListParent.gameObject.SetActive(false);
    }

    void OnExitAttributesList(GameObject obj)
    {
        _attributesListParent.gameObject.SetActive(false);
    }

    bool OnAttributeItem( int index, GameObject obj)
    {
        if (index >= _attributesName.Count)
            return false;

        obj.GetComponent<Button>().onClick.RemoveAllListeners();
        obj.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickAttributeItem(obj); });
        obj.name = _attributesName[index].ToString();
        if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
        {
            obj.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.CONFIG.FPS_ABILITY." + _attributesName[index]);
        }
        else
        {
            obj.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.CONFIG.MOBA_ABILITY." + _attributesName[index]);
        }
        return true;
    }

    void OnClickAttributeItem(GameObject obj)
    {
        _attributesListParent.gameObject.SetActive(false);

        MarketFilterData data = new MarketFilterData(FilterType.Attribute);
        GameManager.Instance._game._transferManager._filterDataList.Add(data);

        if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
        {
            EMGameAblilityFps atr = (EMGameAblilityFps)Enum.Parse(typeof(EMGameAblilityFps), obj.name);
            data.attribute = (int)atr;
        }
        else if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
        {
            EMGameAblilityMoba atr = (EMGameAblilityMoba)Enum.Parse(typeof(EMGameAblilityMoba), obj.name);
            data.attribute = (int)atr;
        }

        _filterScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFilterItemUpdate), GameManager.Instance._game._transferManager._filterDataList.Count);

    }
    #endregion

    #region Result Member
    bool OnMemberItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            item.GetComponent<Button>().onClick.RemoveAllListeners();
            item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickMemberItem(item); });
            return false;
        }

        if (index >= _resultMembers.Count)
        {
            item.SetActive(false);
            return false;
        }

        EMTeamMember m = _resultMembers[index];
        item.GetComponent<UITeamMemberItem>().Show(m);
        item.GetComponent<UITransferMarketResultItem>().Show(m);
        item.GetComponent<Image>().color = _bgColor[index%2];

        if (_membersScrollView.SelectedIndex == index)
        {
            item.GetComponent<Image>().color = _bgColor[2];
        }

        item.name = index.ToString();
        item.SetActive(true);
        return true;
    }

    void OnClickMemberItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _membersScrollView.SelectedIndex = index;
        _membersScrollView.Refresh();
        EMTeamMember m = _resultMembers[index];
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, m._data.id);
    }

    bool SortResult(string type)
    {
        if (type == "value")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x._playerValueTemp.CompareTo(y._playerValueTemp));
            else
                _resultMembers.Sort((x, y) => y._playerValueTemp.CompareTo(x._playerValueTemp));
        }
        else if (type == "age")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x.Age.CompareTo(y.Age));
            else _resultMembers.Sort((x, y) => y.Age.CompareTo(x.Age));
        }
        else if (type == "id")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x._data.nickName.CompareTo(y._data.nickName));
            else _resultMembers.Sort((x, y) => y._data.nickName.CompareTo(x._data.nickName));
        }
        else if (type == "potential")
        {
            if (_bAscending)
                _resultMembers.Sort(new PotentialCompareAscending());
                //_resultMembers.Sort((x, y) => x._data.Overall.CompareTo(y._data.Overall));
            else
                _resultMembers.Sort(new PotentialCompareUnAscending());
                //_resultMembers.Sort((x, y) => y._data.Overall.CompareTo(x._data.Overall));
            //if (_bAscending)
            //    _resultMembers.Sort((x, y) => x._data.Overall.CompareTo(y._data.Overall));
            //else
            //    _resultMembers.Sort((x, y) => y._data.Overall.CompareTo(x._data.Overall));
        }
        else if (type == "follow")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x.follow.CompareTo(y.follow));
            else _resultMembers.Sort((x, y) => y.follow.CompareTo(x.follow));
        }
        else if (type == "club")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => GameManager.Instance._game.GetTeamMember(x._data.id).GetClubName().CompareTo(GameManager.Instance._game.GetTeamMember(y._data.id).GetClubName()));
            else
                _resultMembers.Sort((x, y) => GameManager.Instance._game.GetTeamMember(y._data.id).GetClubName().CompareTo(GameManager.Instance._game.GetTeamMember(x._data.id).GetClubName()));
        }
        else if (type == "nation")
        {
            //_resultMembers.Sort((x, y) => (x._data.nation.CompareTo(y._data.nation) + x._data.region.CompareTo(y._data.region)) * 2);
            if (_bAscending)
                _resultMembers.Sort((x, y) => (x._data.nation.CompareTo(y._data.nation)));
            else _resultMembers.Sort((x, y) => (y._data.nation.CompareTo(x._data.nation)));
        }
        else if (type == "position")
        {
            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
            {
                if (_bAscending)
                    _resultMembers.Sort((y, x) => (((int)x.MobaPosition).CompareTo((int)y.MobaPosition)));
                else
                    _resultMembers.Sort((y, x) => (((int)y.MobaPosition).CompareTo((int)x.MobaPosition)));
            }
            else
            {
                if (_bAscending)
                    _resultMembers.Sort((y, x) => (x._data.position[0].CompareTo(y._data.position[0])));
                else
                    _resultMembers.Sort((y, x) => (y._data.position[0].CompareTo(x._data.position[0])));
            }
        }
        else if (type == "style")
        {
            _resultMembers= SortStyle(_resultMembers, _bAscending);
        }
        else
        {
            return false;
        }

        _membersScrollView.Reload(_resultMembers.Count);
        return true;
    }

    private List<EMTeamMember> SortStyle(List<EMTeamMember> members, bool _bAscending)
    {
        List<EMTeamMember> haveStyle = new List<EMTeamMember>();
        List<EMTeamMember> noStyle = new List<EMTeamMember>();
        for (int i = 0; i < members.Count; i++)
        {
            if (members[i]._data.style.Length > 0)
                haveStyle.Add(members[i]);
            else
                noStyle.Add(members[i]);
        }

        if (_bAscending)
        {
            haveStyle.Sort((x, y) => x._data.style.Length.CompareTo(y._data.style.Length));
            for (int i = 0; i < haveStyle.Count; i++)
            {
                noStyle.Add(haveStyle[i]);
            }
            return noStyle;
        }
        else
        {
            haveStyle.Sort((x, y) => y._data.style.Length.CompareTo(x._data.style.Length));
            for (int i = 0; i < noStyle.Count; i++)
            {
                haveStyle.Add(noStyle[i]);
            }
            return haveStyle;
        }
    }

    #endregion

 
    void OnDisable()
    {
        //排序非常 费时，减少刷新的次数
        _refreshPlayerValueData = new DateTime(1970, 1, 1);
    }

    public void Show(bool reload)
    {
        if (!_inited)
            Init();

        _members = new List<EMTeamMember>();
        foreach(var t in GameManager.Instance._game._teamMember)
        {
            if(t.Value.ContractStatus != ContractStatus.Retired) //退役选手不显示在市场中
                _members.Add(t.Value);
        }

 
        //contition
        _conditionsTypes = new List<string>();
        foreach (string s in Enum.GetNames(typeof(FilterType)))
        {
            if(s!=FilterType.Attribute.ToString())
                _conditionsTypes.Add(s);
        }
        _conditionsList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnConditionItem),_conditionsTypes.Count);

        //attribution
        _attributesName = new List<string>();
        if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
        {
            foreach (string s in Enum.GetNames(typeof(EMGameAblilityFps)))
            {
                if(s!= EMGameAblilityFps.NONE.ToString() && s != EMGameAblilityFps.other.ToString())
                    _attributesName.Add(s);
            }   
        }
        else if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
        {
            foreach (string s in Enum.GetNames(typeof(EMGameAblilityMoba)))
            {
                if (s != EMGameAblilityMoba.NONE.ToString() && s != EMGameAblilityMoba.other.ToString())
                    _attributesName.Add(s);
            }
        }
        _attributesList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnAttributeItem),_attributesName.Count);

        _filterScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnFilterItemUpdate), GameManager.Instance._game._transferManager._filterDataList.Count);

        _bAscending = true;
        _currentBtnTitle = _titleButtonList[0];

        if (reload)
        {
            _transferCenter.onValueChanged.RemoveAllListeners();
            _allMember.onValueChanged.RemoveAllListeners();
            _favouritesMember.onValueChanged.RemoveAllListeners();

            _allMember.isOn = false;
            _favouritesMember.isOn = false;
            _transferCenter.isOn = true;

            _transferCenter.onValueChanged.AddListener(OnToggleTransferCenter);
            _allMember.onValueChanged.AddListener(OnToggleAllMember);
            _favouritesMember.onValueChanged.AddListener(OnToggleFavouritesMember);

            OnToggleTransferCenter(true);
        }
        else
        {
            _membersScrollView.Refresh();
        }
    }
}

public class PlayerValueCompareAscending : IComparer<EMTeamMember>
{
    public int Compare(EMTeamMember x, EMTeamMember y)
    {
        bool knowX = x.Knowledge == 1;
        bool knowY = y.Knowledge == 1;
        if (knowX && knowY)
        {
            return x.PlayerValue.CompareTo(y.PlayerValue);
        }
        else if (knowX)
            return 1;
        else if (knowY)
            return -1;
        else
            return 0;
    }
}

public class PlayerValueCompareUnAscending : IComparer<EMTeamMember>
{
    public int Compare(EMTeamMember y, EMTeamMember x)
    {
        bool knowX = x.Knowledge == 1;
        bool knowY = y.Knowledge == 1;
        if (knowX && knowY)
        {
            return x.PlayerValue.CompareTo(y.PlayerValue);
        }
        else if (knowX)
            return 1;
        else if (knowY)
            return -1;
        else
            return 0;
    }
}

public class PotentialCompareAscending : IComparer<EMTeamMember>
{
    public int Compare(EMTeamMember x, EMTeamMember y)
    {
        bool knowX = x.knowledgeCurrent > 0;
        bool knowY = y.knowledgeCurrent > 0;
        if (knowX && knowY)
        {
            return x.Overall.CompareTo(y.Overall);
        }
        else if (knowX)
            return 1;
        else if (knowY)
            return -1;
        else
            return 0;
    }
}

public class PotentialCompareUnAscending : IComparer<EMTeamMember>
{
    public int Compare(EMTeamMember y, EMTeamMember x)
    {
        //bool knowX = x.knowledgeCurrent == 1;
        //bool knowY = y.knowledgeCurrent == 1;
        bool knowX = x.knowledgeCurrent > 0;
        bool knowY = y.knowledgeCurrent > 0;
        if (knowX && knowY)
        {
            return x.Overall.CompareTo(y.Overall);
        }
        else if (knowX)
            return 1;
        else if (knowY)
            return -1;
        else
            return 0;
    }
}
