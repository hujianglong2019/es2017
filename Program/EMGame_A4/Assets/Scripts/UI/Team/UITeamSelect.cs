using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

public class UITeamSelect : UIBase
{
    public UIWorkshopModsItem _modDetail;
    public UIWorkshopModsItemDetail_Wegame _modDetail_Wegame;
    public UIScrollView2 _teamScroll;
    public UIStaffHead _coach, _observer;
    public UIScrollView3 _memberScroll;
    public Button _btnConfirm;

    public Toggle[] _finance;
    public Toggle[] _gameType;
    public Toggle[] _tutorials;
    public Toggle[] _cloud;

    private bool _init;
    private List<ClubData> _clubs;
    private List<ClubData> _clubsGametype;
    private List<List<ModDataTeamMember>> _members;
    private List<StaffData> _coaches, _observers, _secretary;

    private int _selectIndex;
    private EMGameType _selectGameType;

    void Init()
    {
        if(!_init)
        {
            _teamScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnTeamScrollUpdate));
            _memberScroll.Init(new UIScrollView3.ItemUpdateDeleget(OnMemberScrollUpdate));
            _init = true;
        }
    }

    void OnGameTypeChanged(bool gameType)
    {
        for (int i = 0; i < _gameType.Length; i++)
        {
            if (_gameType[i].isOn)
            {
                Show((EMGameType)(i),0);
                break;
            }
        }
    }

    bool OnTeamScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _clubsGametype.Count)
            return false;

        item.name = index.ToString();

        Sprite sp = ResourceManager.GetClubLogo(_clubsGametype[index].figure);
        if (sp != null)
            item.transform.Find("Icon").GetComponent<Image>().sprite = sp;

        Utility.SetActive(item.transform.Find("Bg").gameObject, index == _selectIndex);

        return true;
    }

    bool OnMemberScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _members[_selectIndex].Count)
            return false;

        EMTeamMember member = new EMTeamMember();
        member._data.nation = _members[_selectIndex][index].nation;
        member._data.firstName = _members[_selectIndex][index].firstName;
        member._data.lastName = _members[_selectIndex][index].lastName;
        member._data.nickName = _members[_selectIndex][index].nickName;
        member._data.birth = _members[_selectIndex][index].birth;
        member._data.region = _members[_selectIndex][index].region;
        member._data.customfigure = _members[_selectIndex][index].customfigure;

        if(_selectGameType== EMGameType.MOBA)
        {
            if (index >= 5 && _members[_selectIndex][index].position != null && Enum.IsDefined(typeof(EMGamePositionMoba), _members[_selectIndex][index].position))
            {
                member._data.position = new string[1] { _members[_selectIndex][index].position };
            }
            else if (index >= 5 && _members[_selectIndex][index].position != null && !Enum.IsDefined(typeof(EMGamePositionMoba), _members[_selectIndex][index].position))
            {
                member._data.position = new string[1] { ((EMGamePositionMoba)(index%5)).ToString() };
            }

            else
            {
                member._data.position = new string[1] { ((EMGamePositionMoba)index).ToString() };
            }
        }
        else if (_selectGameType == EMGameType.FPS)
        {
            if (index >= 5 && _members[_selectIndex][index].position != null && Enum.IsDefined(typeof(EMGamePositionFPS), _members[_selectIndex][index].position))
            {
                member._data.position = new string[1] { _members[_selectIndex][index].position };
            }
            else if (index >= 5 && _members[_selectIndex][index].position != null && !Enum.IsDefined(typeof(EMGamePositionFPS), _members[_selectIndex][index].position))
            {
                member._data.position = new string[1] { ((EMGamePositionFPS)(index % 5)).ToString() };
            }
            else
            {
                member._data.position = new string[1] { ((EMGamePositionFPS)index).ToString() };
            }
        }

        item.GetComponent<UITeamMemberItemBaseinfo>().Show(member);

        return true;
    }

    void Show(EMGameType gameType,int index)
    {
        _selectGameType = gameType;

        _clubsGametype = new List<ClubData>();
        for(int i=0;i< _clubs.Count;i++)
        {
            if(gameType == EMGameType.FPS && _clubs[i].id>=10000)
            {
                _clubsGametype.Add(_clubs[i]);
            }
            else if (gameType == EMGameType.MOBA && _clubs[i].id < 10000)
            { 
                _clubsGametype.Add(_clubs[i]);
            }
        }

        if(_clubsGametype.Count==0)
        {
            _btnConfirm.interactable = false;
            Utility.SetActive(_teamScroll.gameObject, false);
            Utility.SetActive(_memberScroll.gameObject, false);
            Utility.SetActive(_coach.gameObject, false);
            Utility.SetActive(_observer.gameObject, false);
        }
        else
        {
            _btnConfirm.interactable = true;
            Utility.SetActive(_teamScroll.gameObject, true);
            Utility.SetActive(_memberScroll.gameObject, true);
            Utility.SetActive(_coach.gameObject, true);
            Utility.SetActive(_observer.gameObject, true);

            _selectIndex = index;

            _teamScroll.Reload(_clubsGametype.Count);
            _memberScroll.Reload(_members[_selectIndex].Count);

            EMStaff coach = new EMStaff();
            coach._data = _coaches[_selectIndex];
            _coach.Show(coach);

            EMStaff observer = new EMStaff();
            observer._data = _observers[_selectIndex];
            _observer.Show(observer);
        }

    }

    public override void Open(params object[] argument)
    {
        Init();

        base.Open(argument);

        if (SteamManager.Initialized)
        {
            _modDetail_Wegame.gameObject.SetActive(false);
            _modDetail.gameObject.SetActive(true);

            List<ModBase> mods = SteamManager.Instance.ModManager.ModLoader.GetAchivedMods();
            for (int i = 0; i < mods.Count; i++)
            {
                if (mods[i] is ModSteam && (mods[i] as ModSteam).Tags.Contains("CreateTeam"))
                {
                    _modDetail.Show((mods[i] as ModSteam), 0, null, 0, null);
                    break;
                }
                if (mods[i] is ModStaging && (mods[i] as ModStaging).Tags.Contains("CreateTeam"))
                {
                    _modDetail.gameObject.SetActive(false);
                    break;
                }
            }

            _clubs = new List<ClubData>();
            _members = new List<List<ModDataTeamMember>>();
            _coaches = new List<StaffData>();
            _observers = new List<StaffData>();
            _secretary = new List<StaffData>();
            SteamManager.Instance.ModManager.ModLoader.GetCreateTeamModData(ref _clubs, ref _members, ref _coaches, ref _observers, ref _secretary);
        }
        else if (WeGameManager.Initialized)
        {
            _modDetail_Wegame.gameObject.SetActive(true);
            _modDetail.gameObject.SetActive(false);

            List<ModBase> mods = WeGameManager.Instance.ModManager.ModLoader.GetAchivedMods();
            for (int i = 0; i < mods.Count; i++)
            {
                if (mods[i] is ModWeGame && (mods[i] as ModWeGame).Tags.Contains("CreateTeam"))
                {
                    _modDetail_Wegame.Show((mods[i] as ModWeGame));
                    break;
                }
                if (mods[i] is ModStaging && (mods[i] as ModStaging).Tags.Contains("CreateTeam"))
                {
                    _modDetail_Wegame.gameObject.SetActive(false);
                    break;
                }

            }

            _clubs = new List<ClubData>();
            _members = new List<List<ModDataTeamMember>>();
            _coaches = new List<StaffData>();
            _observers = new List<StaffData>();
            _secretary = new List<StaffData>();
            WeGameManager.Instance.ModManager.ModLoader.GetCreateTeamModData(ref _clubs, ref _members, ref _coaches, ref _observers, ref _secretary);
        }

        foreach (var gameType in _gameType)
        {
            gameType.onValueChanged.RemoveAllListeners();
            gameType.isOn = false;
            gameType.onValueChanged.AddListener(OnGameTypeChanged);
        }

        _gameType[1].isOn = true;
        OnGameTypeChanged(true);
    }

    public void OnTeamClick(GameObject go)
    {
        int index = int.Parse(go.name);
        Show(_selectGameType,index);
    }

    public void Back()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginMode, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamSelect, UIManager.CanvasType.normal);
    }

    public void Confirm()
    {
        NewGameData newData = new NewGameData();
        newData.clubName = _clubs[_selectIndex].name;
        newData.nickName = _clubs[_selectIndex].name;
        //newData.continent = LuaManager.Instance.GetContinentNations LuaManager.Instance._continents[_Continent.value];
        newData.nation = _clubs[_selectIndex].nation;
        newData.region = _clubs[_selectIndex].region;

        //游戏类别
        newData.gameType = EMGameType.FPS;
        for (int i = 0; i < _gameType.Length; i++)
        {
            if (_gameType[i].isOn)
            {
                newData.gameType = (EMGameType)(i);
                break;
            }
        }

        //财政
        newData.financeLevel = 0;
        for (int i = 0; i < _finance.Length; i++)
        {
            if (_finance[i].isOn)
            {
                newData.financeLevel = i;
                break;
            }
        }

        //引导
        for (int i = 0; i < _tutorials.Length; i++)
        {
            if (_tutorials[i].isOn)
            {
                PlayerPrefs.SetInt("tutorial", i);
                break;
            }
        }

        newData.tutorial = GameConst.TutorialAvaliable();

        //云存档
        newData.cloud = _cloud[1].isOn;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginLoading, UIManager.CanvasType.normal, true);

        StartCoroutine("NewGame", newData);
    }

    IEnumerator NewGame(NewGameData newData)
    {
        yield return new WaitForSeconds(0.1f);

        GameManager.Instance.NewGame(newData);
        GameManager.Instance._game.SelectClubMod(_clubs[_selectIndex], _members[_selectIndex], _coaches[_selectIndex], _observers[_selectIndex], _secretary[_selectIndex]);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamSelect, UIManager.CanvasType.normal);
    }
}
