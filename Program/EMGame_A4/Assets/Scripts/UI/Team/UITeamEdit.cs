using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections.Generic;
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using XL.Game.Language;

public class UITeamEdit : UIBase {

    public TMPro.TMP_InputField _Name;

    public List<UIClubIcon> _teamIconList;
    public RectTransform _teamSelect;
    public Button _btnNext;
    public Button _btnLast;
    public Text _page;
    private int _pageNumber;
    private int _pageMax;

    public UIScrollView2 _clubIconScrollView;
    protected List<string> _clubIconPath;
    protected List<Sprite> _clubIconSprite;

    public Button _applay;
    public Button _cancel;

    protected List<EMTeam> _modifyTeams;
    protected int _currentTeamIndex;

    [Serializable]
    public class TeamModifyData : ICloneable
    {
        public string name;
        public string figure;

        #region ICloneable 成员
        public object Clone()
        {
            MemoryStream ms = new MemoryStream();

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(ms, this);
            ms.Seek(0, 0);
            object value = bf.Deserialize(ms);
            ms.Close();
            return value;//this.MemberwiseClone();

        }
        #endregion
    }

    public List<TeamModifyData> _modifyDataList;
    public List<TeamModifyData> _modifyDataListNew;


    protected override void Awake()
    {
        base.Awake();

        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        //bg.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _applay.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ApplyEdit);
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Cancel);
        _btnNext.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnPlayerNext);
        _btnLast.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnPlayerLast);

        for (int i = 0; i < _teamIconList.Count; i++)
        {
            _teamIconList[i].name = i.ToString();
            EventTriggerListener.Get(_teamIconList[i].gameObject).onClick = OnClickClubIcon;
        }

        _clubIconScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnClubIconItemUpdate));

 
        _Name.onValueChanged.AddListener(OnTextChangedNickName);
 

    }

    public bool OnClubIconItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= (_clubIconSprite.Count - 1) / UITeamEditClubItemBig._headCount + 1)
            return false;

        item.GetComponent<UITeamEditClubItemBig>().gameObject.SetActive(true);
        item.GetComponent<UITeamEditClubItemBig>().OnSelect(new UnityAction<int>(OnHeadSelect));
        item.GetComponent<UITeamEditClubItemBig>().Show(index,_clubIconSprite);
        return true;
    }

    void OnHeadSelect(int index)
    {
        _clubIconScrollView.Refresh();
        Debug.Log(_clubIconSprite[index]);

        _modifyDataListNew[_currentTeamIndex].figure = _clubIconPath[index];

        int headIndex = _currentTeamIndex % _teamIconList.Count;
        _teamIconList[headIndex].ShowIcon(_modifyDataListNew[_currentTeamIndex].figure);
    }

    void OnClickClubIcon(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int index = int.Parse(obj.name);
        _currentTeamIndex = _pageNumber * _teamIconList.Count + index;

        _teamSelect.anchoredPosition = _teamIconList[index].GetComponent<RectTransform>().anchoredPosition;
        Show(_currentTeamIndex);
    }

    void OnPlayerNext()
    {
        if (_pageNumber < _pageMax - 1)
        {
            _pageNumber++;
            ShowPage();
            ShowTeam();
        }
    }

    void OnPlayerLast()
    {
        if (_pageNumber > 0)
        {
            _pageNumber--;
            ShowPage();
            ShowTeam();
        }
    }

    void ShowPage()
    {
        _pageMax = _modifyTeams.Count / (_teamIconList.Count + 1) + 1;
        _page.text = (_pageNumber + 1).ToString() + "/" + _pageMax.ToString();

        if (_pageNumber == 0)
        {
            _btnLast.interactable = false;
        }
        else
        {
            _btnLast.interactable = true;
        }

        if (_pageNumber < _pageMax - 1)
        {
            _btnNext.interactable = true;
        }
        else
        {
            _btnNext.interactable = false;
        }
    }

    void ShowTeam()
    {
        for (int i = 0; i < _teamIconList.Count; i++)
        {
            int index = _pageNumber * _teamIconList.Count + i;
            if (index < _modifyTeams.Count)
            {
                _teamIconList[i].ShowIcon(_modifyDataListNew[_pageNumber * _teamIconList.Count + i].figure);
                _teamIconList[i].gameObject.SetActive(true);
            }
            else
            {
                _teamIconList[i].gameObject.SetActive(false);
            }
        }

        int headIndex = _currentTeamIndex % _teamIconList.Count;
        OnClickClubIcon(_teamIconList[headIndex].gameObject);
    }

    public void ApplyEdit()
    {
        for(int i=0;i< _modifyTeams.Count;i++ )
        {
            if (Language.Instance.ContainSensitiveWords(_modifyDataListNew[i].name))
            {
                _Name.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
                return;
            }
            EMClub club = _modifyTeams[i].GetClub();
            club._data.name = _modifyDataListNew[i].name;
            club._data.figure = _modifyDataListNew[i].figure;
        }

        UIManager.Instance.RefreshActiveUI();
        Cancel();
    }

    public void Show(int index)
    {
        _Name.text = _modifyDataListNew[index].name;
    }

    public void Cancel()
    {
       UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }

    void OnTextChangedNickName(string text)
    {
        _modifyDataListNew[_currentTeamIndex].name = _Name.text;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length <= 0)
            return;

        int teamid = int.Parse(argument[0].ToString());
        EMTeam currentTeam = GameManager.Instance._game.GetTeam(teamid);
        EMCompetition cp = currentTeam.GetCurrentLeague();

        if(cp != null)
        {
            _modifyTeams = new List<EMTeam>();

            for(int i=0;i< cp.GetCurrentSeason()._teams.Count;i++)
            {
                int id = cp.GetCurrentSeason()._teams[i];
                EMTeam team = GameManager.Instance._game.GetTeam(id);
                _modifyTeams.Add(team);
            }
        }
        else
        {
            _modifyTeams = new List<EMTeam>();
            _modifyTeams.Add(currentTeam);
        }

        for (int i = 0; i < _modifyTeams.Count; i++)
        {
            if (_modifyTeams[i]._data.id == currentTeam._data.id)
            {
                _currentTeamIndex = i;
                break;
            }
        }

        _pageNumber = (_currentTeamIndex - 1)/ _teamIconList.Count;

        _modifyDataList = new List<TeamModifyData>();
        _modifyDataListNew = new List<TeamModifyData>();

        for (int i = 0; i < _modifyTeams.Count; i++)
        {
            TeamModifyData data = new TeamModifyData();
            _modifyDataList.Add(data);
            data.name = _modifyTeams[i].GetClub()._data.name;
            data.figure = _modifyTeams[i].GetClub()._data.figure;
            _modifyDataListNew.Add(data.Clone() as TeamModifyData);
        }

        ShowPage();
        ShowTeam();

        _clubIconPath = new List<string>();
        _clubIconSprite = new List<Sprite>();
        string PlayerDataDir = Path.Combine(Application.persistentDataPath, "GameSaveData/ClubData");
        foreach (string path in Directory.GetFiles(PlayerDataDir))
        {
            //获取所有文件夹中包含后缀为 .prefab 的路径  
            if (System.IO.Path.GetExtension(path) == ".png")
            {
                _clubIconPath.Add(System.IO.Path.GetFileName(path));
                Sprite sp = ResourceManager.GetPersistentDataTexture("ClubData", path);
                if (sp != null)
                    _clubIconSprite.Add(sp);
            }
        }

        _clubIconScrollView.Reload( (_clubIconSprite.Count -1) / UITeamEditClubItemBig._headCount + 1);
    }
}
