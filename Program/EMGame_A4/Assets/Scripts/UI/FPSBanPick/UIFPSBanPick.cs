using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

public class UIFPSBanPick : UIBase
{
    public class FPSMapBanPick
    {
        public bool _randomSelect;
        public int _teamIndex;
        public EMTeam _team;
        public bool _ban;
        public bool _pick;
        public UIFpsMapEditorSelect.CfgFpsMap _map;
    }

    public UIClubIcon _team1Icon;
    public UIClubIcon _team2Icon;

    public UITeamMemberItemBaseinfo _team1MemberInfo;
    public UITeamMemberItemBaseinfo _team2MemberInfo;

    public Button _btnContinue;
    public Button _btnPass;

    public UIFPSBanPickSelectItem _selectingItem;
    public UIFPSBanPickMapSelectedItem _mapSelectedItem;
    public UIFPSBanPickMapSelectingItem _mapSelectingItem;

    private List<UITeamMemberItemBaseinfo> _team1MemberInfos;
    private List<UITeamMemberItemBaseinfo> _team2MemberInfos;

    private List<UIFPSBanPickSelectItem> _selectingItems;
    private List<UIFPSBanPickMapSelectedItem> _mapSelectedItems;
    private List<UIFPSBanPickMapSelectingItem> _mapSelectingItems;

    private EMMatch _match;
    private EMTeam _team1;
    private EMTeam _team2;

    private List<FPSMapBanPick> _banPickOrder;
    private List<FPSMapBanPick> _pickList;
    private Dictionary<int, FPSMapBanPick> _allMapBanPickInfo;

    protected override void Awake()
    {
        base.Awake();

        _team1MemberInfos = new List<UITeamMemberItemBaseinfo>();
        _team1MemberInfos.Add(_team1MemberInfo);

        _team2MemberInfos = new List<UITeamMemberItemBaseinfo>();
        _team2MemberInfos.Add(_team2MemberInfo);

        for (int i = 1; i < 5; i++)
        {
            UITeamMemberItemBaseinfo item = GameObject.Instantiate(_team1MemberInfo);
            _team1MemberInfos.Add(item);
            item.GetComponent<RectTransform>().SetParent(_team1MemberInfo.GetComponent<RectTransform>().parent);
            item.GetComponent<RectTransform>().localPosition = _team1MemberInfo.GetComponent<RectTransform>().localPosition;
            item.GetComponent<RectTransform>().localScale = _team1MemberInfo.GetComponent<RectTransform>().localScale;
            item.GetComponent<RectTransform>().localRotation = _team1MemberInfo.GetComponent<RectTransform>().localRotation;

            item = GameObject.Instantiate(_team2MemberInfo);
            _team2MemberInfos.Add(item);
            item.GetComponent<RectTransform>().SetParent(_team2MemberInfo.GetComponent<RectTransform>().parent);
            item.GetComponent<RectTransform>().localPosition = _team2MemberInfo.GetComponent<RectTransform>().localPosition;
            item.GetComponent<RectTransform>().localScale = _team2MemberInfo.GetComponent<RectTransform>().localScale;
            item.GetComponent<RectTransform>().localRotation = _team2MemberInfo.GetComponent<RectTransform>().localRotation;
        }


        _btnPass.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickPass);
        _btnContinue.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickContinue);


        _mapSelectedItems = new List<UIFPSBanPickMapSelectedItem>();
        _mapSelectedItems.Add(_mapSelectedItem);

        for (int i = 1; i < 5; i++)
        {
            UIFPSBanPickMapSelectedItem item = GameObject.Instantiate(_mapSelectedItem);
            _mapSelectedItems.Add(item);
            item.GetComponent<RectTransform>().SetParent(_mapSelectedItem.GetComponent<RectTransform>().parent);
            item.GetComponent<RectTransform>().localPosition = _mapSelectedItem.GetComponent<RectTransform>().localPosition;
            item.GetComponent<RectTransform>().localScale = _mapSelectedItem.GetComponent<RectTransform>().localScale;
            item.GetComponent<RectTransform>().localRotation = _mapSelectedItem.GetComponent<RectTransform>().localRotation;
        }


        _mapSelectingItems = new List<UIFPSBanPickMapSelectingItem>();
        _mapSelectingItems.Add(_mapSelectingItem);

        for (int i = 1; i < 20; i++)
        {
            UIFPSBanPickMapSelectingItem item = GameObject.Instantiate(_mapSelectingItem);
            _mapSelectingItems.Add(item);
            item.GetComponent<RectTransform>().SetParent(_mapSelectingItem.GetComponent<RectTransform>().parent);
            item.GetComponent<RectTransform>().localPosition = _mapSelectingItem.GetComponent<RectTransform>().localPosition;
            item.GetComponent<RectTransform>().localScale = _mapSelectingItem.GetComponent<RectTransform>().localScale;
            item.GetComponent<RectTransform>().localRotation = _mapSelectingItem.GetComponent<RectTransform>().localRotation;
        }

        _selectingItems = new List<UIFPSBanPickSelectItem>();
        _selectingItems.Add(_selectingItem);
        for (int i = 1; i < 10; i++)
        {
            UIFPSBanPickSelectItem item = GameObject.Instantiate(_selectingItem);
            _selectingItems.Add(item);
            item.GetComponent<RectTransform>().SetParent(_selectingItem.GetComponent<RectTransform>().parent);
            item.GetComponent<RectTransform>().localPosition = _selectingItem.GetComponent<RectTransform>().localPosition;
            item.GetComponent<RectTransform>().localScale = _selectingItem.GetComponent<RectTransform>().localScale;
            item.GetComponent<RectTransform>().localRotation = _selectingItem.GetComponent<RectTransform>().localRotation;
        }
    }

    public void TacticVS(UIFpsMapEditorSelect.CfgFpsMap map)
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FpsTeamTacticVS, UIManager.CanvasType.top,_team1,_team2, _team1.GetAllFpsMapTacticDataPower(map.mapID),_team2.GetAllFpsMapTacticDataPower(map.mapID),false);
        Time.timeScale = 0;
        UIManager.Instance.GetUI(UIModelName.FpsTeamTacticVS, UIManager.CanvasType.top).GetComponent<UIFpsTeamTacticVS>().OnClose = OnTacticVSClosed;
    }

    void OnTacticVSClosed()
    {
        Time.timeScale = 1;
    }

    void OnClickPass()
    {
        _banPickSpeed = 0;
        Utility.SetActive(_btnPass.gameObject, false);
    }

    void OnClickContinue()
    {
        for(int i=0;i< _pickList.Count;i++)
        {
            _match.FpsMapIds.Add(_pickList[i]._map.mapID);
        }

        GameManager.Instance._game.CurrentMatch = _match;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.LoadingMatch, UIManager.CanvasType.top, GameManager.Instance._game.CurrentMatch);
        UIManager.Instance._eventSystem.gameObject.SetActive(false);

        if (_match._isCup)
        {
            EMCup cup = EMCup.GetCup(_match._cupID);
            if (!cup.sponsorLocked)
                cup.sponsorLocked = true;
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        Utility.SetActive(_btnPass.gameObject, true);
        Utility.SetActive(_btnContinue.gameObject, false);

        _match = argument[0] as EMMatch;

        _team1 = _match.Team1;
        _team2 = _match.Team2;
        if (_match.Team2.IsPlayerTeam())
        {
            _team1 = _match.Team2;
            _team2 = _match.Team1;
        }


        _currentBanPickOrder = null;

        ShowBaseInfo();
        GetBanPickData();
        ShowBanPickOrder(_banPickOrder);
        ShowPickList(_pickList);
        ShowBanPickInfo(_allMapBanPickInfo);

        StartCoroutine("StartBanPick");

        //List<string> words = new List<string>();
        //words.Add("test1");
        //words.Add("test2");
        //UIManager.Instance.Command(UIOperation.Show, UIModelName.TutoriaDialog, UIManager.CanvasType.top, words, new UnityAction(OnCloseTutoriaDialog));
    }

    void OnCloseTutoriaDialog()
    {
        StartCoroutine("StartBanPick");
    }

    private int _banpickStep = 0;
    private int _pickStep = 0;
    public Text _banpickMsg;
    public int _banPickWaitTime;
    public FPSMapBanPick _currentBanPickOrder;
    private int _banPickSpeed;

    IEnumerator StartBanPick()
    {
        _banpickStep = 0;
        _banPickSpeed = 1;
        _pickStep = 0;
        while (_banpickStep < _banPickOrder.Count)
        {
            _currentBanPickOrder = _banPickOrder[_banpickStep];
            ShowBanPickOrder(_banPickOrder);
            _selectingItems[_banpickStep].Show(_currentBanPickOrder);

            ShowPickList(_pickList);
            ShowBanPickInfo(_allMapBanPickInfo);

            if (_currentBanPickOrder._team!=null && _currentBanPickOrder._team.IsPlayerTeam())
            {
                _banPickWaitTime = 10;
                while(_banPickWaitTime>0)
                {
                    if(_banPickSpeed>0)
                        yield return new WaitForSeconds(_banPickSpeed);

                    if (_currentBanPickOrder._ban)
                        _banpickMsg.text = Language.Instance.GetText("STRINGS.UI.FPS_BP.MYBAN");// + "..." + Language.Instance.GetText("STRINGS.UI.FPS_BP.LEFTTIME")  + _banPickWaitTime.ToString();
                    else if (_currentBanPickOrder._pick)
                        _banpickMsg.text = Language.Instance.GetText("STRINGS.UI.FPS_BP.MYPICK");// + "..." + Language.Instance.GetText("STRINGS.UI.FPS_BP.LEFTTIME") + _banPickWaitTime.ToString();

                    //pass auto to select
                    if (_banPickSpeed == 0)
                        _banPickWaitTime--;
                }
            }
            else if (_currentBanPickOrder._team != null)
            {
                _banPickWaitTime = 3;
                while (_banPickWaitTime > 0)
                {
                    if (_banPickSpeed > 0)
                        yield return new WaitForSeconds(_banPickSpeed);

                    if (_currentBanPickOrder._ban)
                        _banpickMsg.text = Language.Instance.GetText("STRINGS.UI.FPS_BP.OPPBAN") + "..." + Language.Instance.GetText("STRINGS.UI.FPS_BP.LEFTTIME") + _banPickWaitTime.ToString();
                    else if (_currentBanPickOrder._pick)
                        _banpickMsg.text = Language.Instance.GetText("STRINGS.UI.FPS_BP.OPPPICK") + "..." + Language.Instance.GetText("STRINGS.UI.FPS_BP.LEFTTIME") + _banPickWaitTime.ToString();

                    _banPickWaitTime--;
                }
            }
            else if (_currentBanPickOrder._randomSelect)
            {
                _banPickWaitTime = 3;
                while (_banPickWaitTime > 0)
                {
                    if (_banPickSpeed > 0)
                        yield return new WaitForSeconds(_banPickSpeed);
                    _banpickMsg.text = Language.Instance.GetText("STRINGS.UI.FPS_BP.RANDOMPICK") + "..." + Language.Instance.GetText("STRINGS.UI.FPS_BP.LEFTTIME") + _banPickWaitTime.ToString();
                    _banPickWaitTime--;
                }
            }

            if (_currentBanPickOrder._map == null)
                AutoBanPick(_currentBanPickOrder);

            _banpickStep++;
        }


        _currentBanPickOrder = null;

        _banpickMsg.ShowText("STRINGS.UI.FPS_BP.BPFINISHEDTOSTARTGAME");

        OnClickPass();

        Utility.SetActive(_btnContinue.gameObject, true);

        yield return null;
    }

    public void BanMap(FPSMapBanPick mapInfo, FPSMapBanPick order)
    {
        mapInfo._ban = true;
        mapInfo._teamIndex = order._teamIndex;
        mapInfo._team = order._team;
        mapInfo._randomSelect = order._randomSelect;
        order._map = mapInfo._map;

        ShowPickList(_pickList);
        ShowBanPickInfo(_allMapBanPickInfo);
    }

    public void PickMap(FPSMapBanPick mapInfo, FPSMapBanPick order)
    {
        mapInfo._ban = false;
        mapInfo._pick = true;
        mapInfo._teamIndex = order._teamIndex;
        mapInfo._team = order._team;
        mapInfo._randomSelect = order._randomSelect;
        order._map = mapInfo._map;
        _pickList[_pickStep] = mapInfo;
        _pickStep++;

        ShowPickList(_pickList);
        ShowBanPickInfo(_allMapBanPickInfo);
    }

    void AutoBanPick(FPSMapBanPick order)
    {
        List<FPSMapBanPick> selectList = new List<FPSMapBanPick>();
        if(order._ban)
        {
            foreach ( var map in _allMapBanPickInfo)
            {
                if(map.Value._team == null)
                {
                    selectList.Add(map.Value);
                }
            }

            if (selectList.Count == 0)
            {
                foreach (var map in _allMapBanPickInfo)
                {
                    selectList.Add(map.Value);
                }
            }

            if (selectList.Count>0)
            {
                FPSMapBanPick banMap = selectList[Utility.Random(new System.Random(),0, selectList.Count)];
                BanMap(banMap, order);
            }
        }
        else if (order._pick)
        {
            foreach (var map in _allMapBanPickInfo)
            {
                if (map.Value._team == null)
                {
                    selectList.Add(map.Value);
                }
            }

            if (selectList.Count == 0)
            {
                foreach (var map in _allMapBanPickInfo)
                {
                    selectList.Add(map.Value);
                }
            }

            if (selectList.Count > 0)
            {
                FPSMapBanPick pickMap = selectList[Utility.Random(GameManager.Instance._random, 0, selectList.Count)];
                PickMap(pickMap, order);
            }
        }

    }

    void GetBanPickData()
    {
        _allMapBanPickInfo = new Dictionary<int, FPSMapBanPick>();
        foreach (var m in GameManager.Instance._game._fpsMapDatas)
        {
            FPSMapBanPick map = new FPSMapBanPick();
            map._map = m.Value;
            _allMapBanPickInfo.Add(m.Key, map);
        }

        // 1ban 0ban 1ban 0pick
        if ( _match._gameSystem == EMCupCompetitionSystem.BO1)
        {
            int banFirstIndex = Utility.Random(new System.Random(), 0, 2);

            _banPickOrder = new List<FPSMapBanPick>();
            FPSMapBanPick order = new FPSMapBanPick();
            order._teamIndex = banFirstIndex;
            if(banFirstIndex==0)
                order._team = _team1;
            else order._team = _team2;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            banFirstIndex = 1 - banFirstIndex;
            order._teamIndex = banFirstIndex;
            if (banFirstIndex == 0)
                order._team = _team1;
            else order._team = _team2;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            banFirstIndex = 1 - banFirstIndex;
            order._teamIndex = banFirstIndex;
            if (banFirstIndex == 0)
                order._team = _team1;
            else order._team = _team2;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            banFirstIndex = 1 - banFirstIndex;
            order._teamIndex = banFirstIndex;
            if (banFirstIndex == 0)
                order._team = _team1;
            else order._team = _team2;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            _pickList = new List<FPSMapBanPick>();
            _pickList.Add(new FPSMapBanPick());
        }
        else if (_match._gameSystem == EMCupCompetitionSystem.BO2)
        {
            _banPickOrder = new List<FPSMapBanPick>();
            FPSMapBanPick order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            _pickList = new List<FPSMapBanPick>();
            _pickList.Add(new FPSMapBanPick());
            _pickList.Add(new FPSMapBanPick());
        }
        else if (_match._gameSystem == EMCupCompetitionSystem.BO3)
        {
            _banPickOrder = new List<FPSMapBanPick>();
            FPSMapBanPick order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._randomSelect = true;
            order._teamIndex = -1;
            order._team = null;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            _pickList = new List<FPSMapBanPick>();
            _pickList.Add(new FPSMapBanPick());
            _pickList.Add(new FPSMapBanPick());
            _pickList.Add(new FPSMapBanPick());
        }
        else if (_match._gameSystem == EMCupCompetitionSystem.BO5)
        {
            _banPickOrder = new List<FPSMapBanPick>();
            FPSMapBanPick order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);


            order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = true;
            order._pick = false;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 0;
            order._team = _team1;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._teamIndex = 1;
            order._team = _team2;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            order = new FPSMapBanPick();
            order._randomSelect = true;
            order._teamIndex = -1;
            order._team = null;
            order._ban = false;
            order._pick = true;
            _banPickOrder.Add(order);

            _pickList = new List<FPSMapBanPick>();
            _pickList.Add(new FPSMapBanPick());
            _pickList.Add(new FPSMapBanPick());
            _pickList.Add(new FPSMapBanPick());
            _pickList.Add(new FPSMapBanPick());
            _pickList.Add(new FPSMapBanPick());
        }

    }

    void ShowBaseInfo()
    {
        _team1Icon.ShowIcon(_team1.GetClub());
        _team2Icon.ShowIcon(_team2.GetClub());

        for (int i = 0; i < _team1._data.members.Count && i < 5; i++)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(_team1._data.members[i]);
            _team1MemberInfos[i].Show(m);
        }

        for (int i = 0; i < _team2._data.members.Count && i < 5; i++)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(_team2._data.members[i]);
            _team2MemberInfos[i].Show(m);
        }
    }

    void ShowBanPickOrder(List<FPSMapBanPick> banpickorder)
    {
        foreach (var item in _selectingItems)
        {
            Utility.SetActive(item.gameObject, false);
        }

        for (int i = 0; i < banpickorder.Count; i++)
        {
            Utility.SetActive(_selectingItems[i].gameObject, true);
            _selectingItems[i].Init(banpickorder[i]);
        }
    }

    void ShowPickList(List<FPSMapBanPick> pickList)
    {
        foreach(var item in _mapSelectedItems)
        {
            Utility.SetActive(item.gameObject, false);
        }

        for(int i=0;i< pickList.Count;i++)
        {
            Utility.SetActive(_mapSelectedItems[i].gameObject, true);
            _mapSelectedItems[i].Show(pickList[i]);
        }
    }

    void ShowBanPickInfo(Dictionary<int, FPSMapBanPick> allMapBanPickInfo)
    {
        foreach (var item in _mapSelectingItems)
        {
            Utility.SetActive(item.gameObject, false);
        }

        int i = 0;
        foreach(var dataItem in allMapBanPickInfo)
        {
            Utility.SetActive(_mapSelectingItems[i].gameObject, true);
            _mapSelectingItems[i].Show(dataItem.Value,this,_team1,_team2);
            i++;
        }
    }
}
