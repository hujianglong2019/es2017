using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using LuaInterface;

public class UITeamInit : UIBase
{
    public Button _btnRandomTeammember;
    public bool _bRandomTeammember;

    public UITeamMember _memberDetail;
    public UIStaffDetail _staffDetail;

    public List<UITeamMemberItemBaseinfo> _members;
    public List<UIStaffHead> _coaches;
    public List<UIStaffHead> _observers;
    public float _deltaWidth, _deltaHeight;

    private EMTeam _team;
    private int _leagueLevel;
    private EMGameType _game;
    private EMDivision _division;
    private List<LuaManager.CfgPlayerMemberRandom> _memberRandom;
    private LuaManager.CfgPlayerStaffRandom _staffRandom;

    private int _detailType, _detailIndex;

    private LuaDictTable _staffConfig;

    private List<string> _nameRecord, _idRecord;
    
    void ShowTeamMember()
    {
        for (int i = 0; i < _team._data.members.Count; i++)
        {
            if(i >= _members.Count)
            {
                UITeamMemberItemBaseinfo newMember = Instantiate(_members[0]);
                RectTransform template = _members[0].GetComponent<RectTransform>();
                newMember.transform.SetParent(template.parent);
                newMember.transform.localScale = Vector3.one;
                newMember.transform.localPosition = Vector3.zero;
                _members.Add(newMember);
                newMember.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + ((_members.Count - 1) % 5) * (template.sizeDelta.x + _deltaWidth), template.anchoredPosition.y - (_members.Count / 5 + (_members.Count % 5 == 0 ? -1 : 0)) * (template.sizeDelta.y + _deltaHeight));
            }
            _members[i].gameObject.name = i.ToString();
            Utility.SetActive(_members[i].gameObject, true);
            _members[i].Show(GameManager.Instance._game.GetTeamMember(_team._data.members[i]));
        }

        for (int i = _team._data.members.Count; i < _members.Count; i++)
        {
            Utility.SetActive(_members[i].gameObject, false);
        }
    }

    void ShowCoach()
    {
        List<int> coaches = GameManager.Instance._game._staffManager.coaches;
        for (int i = 0; i < coaches.Count; i++)
        {
            if (i >= coaches.Count)
            {
                UIStaffHead newCoach = Instantiate(_coaches[0]);
                RectTransform template = _coaches[0].GetComponent<RectTransform>();
                newCoach.transform.SetParent(template.parent);
                newCoach.transform.localScale = Vector3.one;
                newCoach.transform.localPosition = Vector3.zero;
                newCoach.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + ((_coaches.Count - 1) % 5) * (template.sizeDelta.x + _deltaWidth), template.anchoredPosition.y - (_coaches.Count / 5 + (_coaches.Count % 5 == 0 ? -1 : 0)) * (template.sizeDelta.y + _deltaHeight));
                _coaches.Add(newCoach);
            }
            _coaches[i].gameObject.name = i.ToString();
            Utility.SetActive(_coaches[i].gameObject, true);
            _coaches[i].Show(coaches[i]);
        }

        for (int i = coaches.Count; i < _coaches.Count; i++)
        {
            Utility.SetActive(_coaches[i].gameObject, false);
        }
    }

    void ShowObserver()
    {
        List<int> observers = GameManager.Instance._game._staffManager.observers;
        for (int i = 0; i < observers.Count; i++)
        {
            if (i >= observers.Count)
            {
                UIStaffHead newCoach = Instantiate(_observers[0]);
                RectTransform template = _observers[0].GetComponent<RectTransform>();
                newCoach.transform.SetParent(template.parent);
                newCoach.transform.localScale = Vector3.one;
                newCoach.transform.localPosition = Vector3.zero;
                newCoach.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + ((_observers.Count - 1) % 5) * (template.sizeDelta.x + _deltaWidth), template.anchoredPosition.y - (_observers.Count / 5 + (_observers.Count % 5 == 0 ? -1 : 0)) * (template.sizeDelta.y + _deltaHeight));
                _observers.Add(newCoach);
            }
            _observers[i].gameObject.name = i.ToString();
            Utility.SetActive(_observers[i].gameObject, true);
            _observers[i].Show(observers[i]);
        }

        for (int i = observers.Count; i < _observers.Count; i++)
        {
            Utility.SetActive(_observers[i].gameObject, false);
        }
    }

    void GetStaffConfig(int id, ref string name, ref EMNation nation, ref string head)
    {
        string debug = "";
        try
        {
            foreach (var item in _staffConfig)
            {
                LuaTable staffTable = (LuaTable)item.Value;
                int staffId = 0;
                if(int.TryParse(staffTable["id"].ToString(),out staffId))
                {
                    if (staffId == id)
                    {
                        debug = "line1";
                        name = staffTable["name"].ToString();
                        debug = "line2";
                        if (!string.IsNullOrEmpty(staffTable["nation"].ToString()) && Enum.IsDefined(typeof(EMNation), staffTable["nation"].ToString()))
                        {
                            nation = (EMNation)Enum.Parse(typeof(EMNation), staffTable["nation"].ToString());
                        }
                        else
                        {
                            debug = "line3";
                            //random nation
                            int index = Utility.Random(GameManager.Instance._random, 1, Enum.GetNames(typeof(EMNation)).Length);
                            debug = "line4index" + index;
                            nation = (EMNation)index;
                        }
                        debug = "line5";
                        head = staffTable["headIcon"].ToString();
                        break;
                    }
                }
                else
                {
                    Utility.LogError("GetStaffConfig Error:" +" Staff ID = " + id.ToString());
                }
            }
        }
        catch (Exception e)
        {
            Utility.LogError("GetStaffConfig Error:" + e.Message + " ,  Staff ID = " + id.ToString() + debug);
        }

    }

    void OnMemberChange()
    {
        ShowTeamMember();

        _memberDetail.Show(GameManager.Instance._game.GetTeamMember(_team._data.members[_detailIndex]));
    }

    void OnStaffChange()
    {
        ShowCoach();
        ShowObserver();

        if(_detailType == 1)
            _staffDetail.Show(GameManager.Instance._game._staffManager.coaches[_detailIndex]);
        else
            _staffDetail.Show(GameManager.Instance._game._staffManager.observers[_detailIndex]);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _leagueLevel = (int)argument[0];
        _game = (EMGameType)argument[1];
        _division = (EMDivision)argument[2];
        _bRandomTeammember = !GameManager.Instance._game.IsModCreateTeammember();

        _staffConfig = LuaManager.Instance.GetTable("CfgStaff").ToDictTable();

        _memberRandom = LuaManager.Instance.GetCfgPlayerMemberRandom(_game, _division, _leagueLevel);
        _staffRandom = LuaManager.Instance.GetCfgPlayerStaffRandom(_game, _division, _leagueLevel);

        _team = GameManager.Instance._game.GetPlayerTeam();

        _detailType = 0;
        _detailIndex = 0;

        Utility.SetActive(_btnRandomTeammember.gameObject, _bRandomTeammember);

        if(_bRandomTeammember)
            RandomTeamMember();

        RandomCoach();
        RandomObserver();

        ShowTeamMember();
        ShowCoach();
        ShowObserver();

        ShowMemberDetail(_members[0].gameObject);

        _nameRecord = new List<string>();
        _idRecord = new List<string>();
        foreach (var member in _team._data.members)
        {
            EMTeamMember mem = GameManager.Instance._game.GetTeamMember(member);
            _nameRecord.Add(mem._data.name);
            _idRecord.Add(mem._data.nickName);
        }

        (UIManager.Instance.GetUI(UIModelName.UITeamMemberEdit, UIManager.CanvasType.top) as UITeamMemberEdit)._editCallback = OnMemberChange;
        (UIManager.Instance.GetUI(UIModelName.UIStaffMemberEdit, UIManager.CanvasType.top) as UIStaffMemberEdit)._editCallback = OnStaffChange;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        (UIManager.Instance.GetUI(UIModelName.UITeamMemberEdit, UIManager.CanvasType.top) as UITeamMemberEdit)._editCallback = null;
        (UIManager.Instance.GetUI(UIModelName.UIStaffMemberEdit, UIManager.CanvasType.top) as UIStaffMemberEdit)._editCallback = null;
    }

    public void ShowMemberDetail(GameObject item)
    {
        int index = int.Parse(item.name);

        _detailType = 0;
        _detailIndex = index;

        Utility.SetActive(_memberDetail.gameObject, true);
        Utility.SetActive(_staffDetail.gameObject, false);

        _memberDetail.HideCenterSide();
        _memberDetail.Show(GameManager.Instance._game.GetTeamMember(_team._data.members[index]));
    }

    public void ShowCoachDetail(GameObject item)
    {
        int index = int.Parse(item.name);

        _detailType = 1;
        _detailIndex = index;

        Utility.SetActive(_memberDetail.gameObject, false);
        Utility.SetActive(_staffDetail.gameObject, true);

        _staffDetail.HideCenterSide();
        _staffDetail.Show(GameManager.Instance._game._staffManager.coaches[index]);
    }

    public void ShowObserverDetail(GameObject item)
    {
        int index = int.Parse(item.name);

        _detailType = 2;
        _detailIndex = index;

        Utility.SetActive(_memberDetail.gameObject, false);
        Utility.SetActive(_staffDetail.gameObject, true);

        _staffDetail.HideCenterSide();
        _staffDetail.Show(GameManager.Instance._game._staffManager.observers[index]);
    }

    public void RandomTeamMember()
    {
        LuaManager.CfgPlayerMemberRandom random = _memberRandom[Utility.Random(GameManager.Instance._random, 0, _memberRandom.Count)];
        List<string> positions = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            List<int> avaliableMembers = new List<int>();
            foreach (var item in random.members[i])
            {
                TeamMemberRandomTemplate template = GameManager.Instance._game._regenManager._teamMemberTemplate[item];
                string pos = template.position[0].Split('_')[1].ToLower();
                if (!positions.Contains(pos))
                {
                    avaliableMembers.Add(item);
                }
            }

            int templeID = avaliableMembers[Utility.Random(GameManager.Instance._random, 0, avaliableMembers.Count)];
            TeamMemberRandomTemplate t = GameManager.Instance._game._regenManager._teamMemberTemplate[templeID];
            string position = t.position[0].Split('_')[1].ToLower();
            int index = 0;
            if(_game == EMGameType.MOBA)
            {
                string[] names = Enum.GetNames(typeof(EMGamePositionMoba));
                for(int j = 0; j < 5; j ++)
                {
                    if (names[j].ToLower() == position)
                    {
                        index = j;
                        break;
                    }
                }
            }
            else
            {
                string[] names = Enum.GetNames(typeof(EMGamePositionFPS));
                for (int j = 0; j < 5; j++)
                {
                    if (names[j].ToLower() == position)
                    {
                        index = j;
                        break;
                    }
                }
            }

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(_team._data.members[index]);
            GameManager.Instance._game._regenManager.ResetTeamMember(member, member._data.game, EMDivision.NONE, templeID);
            positions.Add(member._data.position[0].ToLower());
            member._contracts.Clear();
            member.NewContractPlayer(2);
        }

        for (int i = 5; i < _team._data.members.Count; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(_team._data.members[i]);
            int templeID = random.bench[Utility.Random(GameManager.Instance._random, 0, random.bench.Length)];
            GameManager.Instance._game._regenManager.ResetTeamMember(member, member._data.game, EMDivision.NONE, templeID);
            member._contracts.Clear();
            member.NewContractPlayer(2);
        }

        ShowTeamMember();

        if(_detailType == 0)
        {
            ShowMemberDetail(_members[_detailIndex].gameObject);
        }
    }

    public void RandomCoach()
    {
        if (_staffRandom.coach.Length == 0)
            return;

        List<int> coaches = GameManager.Instance._game._staffManager.coaches;
        for (int i = coaches.Count - 1; i >= 0; i--)
        {
            EMStaff coach = GameManager.Instance._game.GetStaff(coaches[i]);
            if(i == 0 && null != GameManager.Instance._game.modCoach)
            {
                GetStaffConfig(coach._data.id, ref coach._data.name, ref coach._data.nation, ref coach._data.head);
            }
            coach.Terminate(false);
        }

        EMStaff newCoach = GameManager.Instance._game.GetStaff(_staffRandom.coach[Utility.Random(GameManager.Instance._random, 0, _staffRandom.coach.Length)]);
        newCoach.SignUp(_team._data.id, 2);

        if(null != GameManager.Instance._game.modCoach)
        {
            if (!string.IsNullOrEmpty(GameManager.Instance._game.modCoach.name))
                newCoach._data.name = GameManager.Instance._game.modCoach.name;
            newCoach._data.nation = GameManager.Instance._game.modCoach.nation;
            if(!string.IsNullOrEmpty(GameManager.Instance._game.modCoach.head))
                newCoach._data.head = GameManager.Instance._game.modCoach.head;
            if (!string.IsNullOrEmpty(GameManager.Instance._game.modCoach.birth))
                newCoach._data.birth = GameManager.Instance._game.modCoach.birth;
        }

        ShowCoach();

        if (_detailType == 1)
        {
            ShowCoachDetail(_coaches[_detailIndex].gameObject);
        }
    }

    public void RandomObserver()
    {
        if (_staffRandom.observer.Length == 0)
            return;

        List<int> observers = GameManager.Instance._game._staffManager.observers;
        for (int i = observers.Count - 1; i >= 0; i--)
        {
            EMStaff observer = GameManager.Instance._game.GetStaff(observers[i]);
            if (i == 0 && null != GameManager.Instance._game.modObserver)
            {
                GetStaffConfig(observer._data.id, ref observer._data.name, ref observer._data.nation, ref observer._data.head);
            }
            observer.Terminate(false);
        }

        EMStaff newObserver = GameManager.Instance._game.GetStaff(_staffRandom.observer[Utility.Random(GameManager.Instance._random, 0, _staffRandom.observer.Length)]);
        newObserver.SignUp(_team._data.id, 2);
        if (null != GameManager.Instance._game.modObserver)
        {
            if (!string.IsNullOrEmpty(GameManager.Instance._game.modObserver.name))
                newObserver._data.name = GameManager.Instance._game.modObserver.name;
            newObserver._data.nation = GameManager.Instance._game.modObserver.nation;
            if (!string.IsNullOrEmpty(GameManager.Instance._game.modObserver.head))
                newObserver._data.head = GameManager.Instance._game.modObserver.head;
            if (!string.IsNullOrEmpty(GameManager.Instance._game.modObserver.birth))
                newObserver._data.birth = GameManager.Instance._game.modObserver.birth;
        }

        ShowObserver();

        if (_detailType == 2)
        {
            ShowObserverDetail(_observers[_detailIndex].gameObject);
        }
    }

    public void Back()
    {
        GameManager.Instance._game.ResetPlayerCompetitionData();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamInit, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.LeagueSelect, UIManager.CanvasType.normal);

        for (int i = 0; i < _nameRecord.Count; i ++)
        {
            if(_team._data.members.Count > i)
                GameManager.Instance._game.GetTeamMember(_team._data.members[i])._data.name = _nameRecord[i];
        }
    }

    public void Confirm()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamInit, UIManager.CanvasType.normal);

        GameManager.Instance._game.InitPlayerData(_leagueLevel);
        GameManager.Instance._game.ClearGameData();
        GameManager.Instance._game._emailManager.SendMonthClubRemind();
        if (GameConst.TutorialAvaliable())
            GameManager.Instance._game._emailManager.SendTutorialSearch();
        GameManager.Instance._game._emailManager.SentWelcomeEmail(GameManager.Instance._game._newData);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.GameMain, UIManager.CanvasType.normal, true);
        FacilityManager3D.Instance.ShowBuild();

        //固定存档的新手引导
        //if(GameManager.Instance._game._tutorial)
        //{
        //    UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginLoading, UIManager.CanvasType.normal, false);

        //    string pathString = Application.streamingAssetsPath + "/GameSave/CraftsmanGames_FPS_WorldChampionshipFinal.sav";
        //    SaveFileInfo file = new SaveFileInfo();
        //    file.fileInfo = new System.IO.FileInfo(pathString);
        //    GameManager.Instance._saveSystem.Load(file, true);
        //}
    }
}
