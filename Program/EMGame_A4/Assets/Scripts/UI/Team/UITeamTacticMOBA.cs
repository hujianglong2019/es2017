using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticMOBA : MonoBehaviour
{
    public UIScrollView2 _players;
    //public UIPerGameOverviewMobaMap _map;
    //public Slider[] _teamInstruction;
    public UITeamTacticLineupSelect _lineupSelect;
    public Button _banOrderBTN;
    public Button _banBtn;
    public GameObject _noRegisterHint;
    public Transform _banSelect;

    /** Tactics
    public Dropdown _tactics;
    public UIScrollView2 _tacticsScroll;
    public GameObject _createLabel;
    public Button _btnCreate, _btnEdit, _btnDelete;
    **/

    public Dropdown _gankJungleDrop, _gankMidDrop, _laneTopDrop, _laneMidDrop, _laneBotDrop;
    public Text _gankJungleText, _gankMidText, _laneTopText, _laneMidText, _laneBotText;

    public ToggleGroup _handAuto;
    public GameObject _shineText;
    
    protected EMTeam _team;
    protected List<EMTeamMember> _member;
    protected List<string> _tacticNames;
    protected int _currentPlayerIndex;

    public UITeamTacticMOBADynamicManager _tacticManagerPerfab;
    private UITeamTacticMOBADynamicManager _tacticManager;

    public Button _btnTacticSettingDetail;

    private bool _checkRegister = false;

    void Awake()
    {
        //_btnCreate.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCreateClick);
        //_btnEdit.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnEditClick);
        //_btnDelete.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnDeleteClick);
        //_tactics.onValueChanged.AddListener(onTacticChange);
        _players.Init(new UIScrollView2.ItemUpdateDeleget(OnPlayerItemUpdate));
        //_tacticsScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnTacticItemUpdate));

        _btnTacticSettingDetail.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnDetailClick);

        for (int i = 0; i < _handAuto.transform.childCount; i++)
        {
            _handAuto.transform.GetChild(i).GetComponent<Toggle>().onValueChanged.AddListener(ToggleChange);
        }

        //init dropdown content
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < 5; i++)
        {
            string name = Language.Instance.GetText("STRINGS.UI.TACTICMOBA.GANKOPTION" + (i + 1));
            dropData.options.Add(new Dropdown.OptionData(name));
        }
        _gankJungleDrop.ClearOptions();
        _gankMidDrop.ClearOptions();

        _gankJungleDrop.AddOptions(dropData.options);
        dropData.options.RemoveAt(0); //中单没有"游走中路"选项
        _gankMidDrop.AddOptions(dropData.options);

        dropData.options.Clear();
        for (int i = 0; i < 3; i++)
        {
            string name = Language.Instance.GetText("STRINGS.UI.TACTICMOBA.LANEOPTION" + (i + 1));
            dropData.options.Add(new Dropdown.OptionData(name));
        }
        _laneTopDrop.ClearOptions();
        _laneMidDrop.ClearOptions();
        _laneBotDrop.ClearOptions();

        _laneTopDrop.AddOptions(dropData.options);
        _laneMidDrop.AddOptions(dropData.options);
        _laneBotDrop.AddOptions(dropData.options);

        _gankJungleDrop.onValueChanged.AddListener(OnGankJungleChanged);
        _gankMidDrop.onValueChanged.AddListener(OnGankMidChanged);
        _laneTopDrop.onValueChanged.AddListener(OnLaneTopChanged);
        _laneMidDrop.onValueChanged.AddListener(OnLaneMidChanged);
        _laneBotDrop.onValueChanged.AddListener(OnLaneBotChanged);
    }

    void ToggleChange(bool value)
    {
        for (int i = 0; i < _handAuto.transform.childCount; i++)
        {
            if (_handAuto.transform.GetChild(i).GetComponent<Toggle>().isOn)
            {
                if (_handAuto.transform.GetChild(i).name == "Hand")
                    GameManager.Instance.isHand = true;
                else
                    GameManager.Instance.isHand = false;
                return;
            }
        }
    }

    void OnGankJungleChanged(int index)
    {
        _team._data.Gank_Jungle = index;
        _gankJungleText.ShowText("STRINGS.UI.TACTICMOBA.GANKDESC" + (index + 1));
    }

    void OnGankMidChanged(int index)
    {
        _team._data.Gank_Mid = index + 1;
        _gankMidText.ShowText("STRINGS.UI.TACTICMOBA.GANKDESC" + (index + 2));
    }

    void OnLaneTopChanged(int index)
    {
        _team._data.Attitude_Top = index;
        _laneTopText.ShowText("STRINGS.UI.TACTICMOBA.LANEDESC" + (index + 1));
    }

    void OnLaneMidChanged(int index)
    {
        _team._data.Attitude_Mid = index;
        _laneMidText.ShowText("STRINGS.UI.TACTICMOBA.LANEDESC" + (index + 1));
    }

    void OnLaneBotChanged(int index)
    {
        _team._data.Attitude_Bot = index;
        _laneBotText.ShowText("STRINGS.UI.TACTICMOBA.LANEDESC" + (index + 1));
    }

    public void RefreshInit()
    {
        _players.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPlayerItemUpdate));
    }

    bool OnPlayerItemUpdate(bool init, int index, GameObject item)
    {
        if (_team == null)
            return false;

        if (index >= _member.Count)
            return false;

        if (!init)
        {
            item.name = index.ToString();
            item.GetComponent<UITeamTacticMOBAPlayerItem>()._btnChange.name = index.ToString();
            EventTriggerListener.Get(item.GetComponent<UITeamTacticMOBAPlayerItem>()._btnChange.gameObject).onClick = OnChangeClick;
            item.GetComponent<UITeamTacticMOBAPlayerItem>().Show(index, _team, _member[index], _players, _checkRegister);

            if (index < 5)
            {
                string gameType = "STRINGS.CONFIG.POSITION_" + EMGameType.MOBA.ToString().ToUpper() + ".";
                item.GetComponent<UITeamTacticMOBAPlayerItem>()._playerPosition.ShowText(gameType + ((EMGamePositionMoba)index).ToString().ToUpper());
                item.GetComponent<UITeamTacticMOBAPlayerItem>()._btnChange.gameObject.SetActive(true);
            }
            else
            {
                item.GetComponent<UITeamTacticMOBAPlayerItem>()._playerPosition.ShowText("STRINGS.UI.MOBA_BP.BENCH");
                item.GetComponent<UITeamTacticMOBAPlayerItem>()._btnChange.gameObject.SetActive(false);
            }
        }
      
        return true;
    }

    bool OnTacticItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _tacticNames.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UITeamTacticMOBAItem>().Show(_tacticNames[index], index == GameManager.Instance._game._tacticManager._currentTacticIndex);

        return true;
    }

    void OnChangeClick(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        _lineupSelect.GetComponent<RectTransform>().SetParent(obj.GetComponent<RectTransform>(), false);
        _lineupSelect.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        _lineupSelect.gameObject.SetActive(true);
        _currentPlayerIndex = int.Parse(obj.name);
        _lineupSelect.Show(_currentPlayerIndex, GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember(), _checkRegister);

        _lineupSelect.GetComponent<RectTransform>().SetParent(_players.transform.parent, true);
        _lineupSelect.GetComponent<RectTransform>().SetAsLastSibling();

        _lineupSelect.OnSelectChanged.RemoveAllListeners();
        _lineupSelect.OnSelectChanged.AddListener(OnLineupSelected);
    }

    void OnDetailClick()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.MobaTacticSettings, UIManager.CanvasType.normal);
    }

    void OnLineupSelected(int playerIndex)
    {
        _team._data.ExchangeMember(playerIndex, _currentPlayerIndex);
        Show(_team);
        _lineupSelect.gameObject.SetActive(false);
    }

    #region Team Instruction

    public void OnTeamInstruction1ValueChanged(Slider slider)
    {
        if (null != _team)
        {
            int i = int.Parse(slider.name);
            _team._data.mobaLineupData.teamInstruction[i] = (int)(slider.value * 4);
        }
    }

    #endregion

    public void Show(EMTeam team, bool checkRegister = false)
    {
        _shineText.SetActive(false);
        _checkRegister = checkRegister;
        _team = team;
        _member = _team.GetAllTeamMember();
        _players.Reload(_member.Count);

        for (int i = 0; i < _banSelect.childCount; i++)
        {
            _banSelect.GetChild(i).GetChild(1).gameObject.SetActive(false);
            if (i < GameManager.Instance._game.GetPlayerTeam()._data.getBanList.Length)
            {
                if (GameManager.Instance._game.GetPlayerTeam()._data.getBanList[i] == 0)
                    continue;
                _banSelect.GetChild(i).GetChild(1).gameObject.SetActive(true);
                _banSelect.GetChild(i).GetChild(1).GetComponent<HeroIcon>().Show(GameManager.Instance._game.GetPlayerTeam()._data.banList[i]);
            }       
        }

        
        //for(int i=0;i< _team._data.mobaLineupData.teamInstruction.Length;i++)
        //{
        //    _teamInstruction[i].value = (float)_team._data.mobaLineupData.teamInstruction[i]/4;
        //}

        bool noRegister = false;
        //if (checkRegister)
        //{
        //    for (int i = 0; i < 5; i++)
        //    {
        //        if (null != GameManager.Instance._game._registerMembers)
        //        {
        //            List<int> register = GameManager.Instance._game._registerMembers[(int)_member[i]._data.game];
        //            if (null != register && register.Count > 0)
        //            {
        //                if (!register.Contains(_member[i]._data.id))
        //                {
        //                    noRegister = true;
        //                    break;
        //                }
        //            }
        //        }
        //    }
        //}

        _noRegisterHint.SetActive(noRegister);

        //_map.Show(team, team);

        /** Tactics
        List<MobaTaskSequence> tactics = GameManager.Instance._game._tacticManager._tactics;
        _tacticNames = new List<string>();
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < tactics.Count; i++)
        {
            string name = Language.Instance.GetText(tactics[i]._tacticName);
            dropData.options.Add(new Dropdown.OptionData(name));
            _tacticNames.Add(name);
        }
        _tactics.ClearOptions();
        _tactics.AddOptions(dropData.options);
        _tactics.value = GameManager.Instance._game._tacticManager._currentTacticIndex;

        onTacticChange(_tactics.value);

        _createLabel.SetActive(tactics.Count == GameManager.Instance._game._tacticManager.TemplateCount);
        //_btnEdit.interactable = chunks.Count > 0;

        if (tactics.Count > 0)
        {
            _tactics.value = GameManager.Instance._game._tacticManager._currentTacticIndex;
        }

        _tacticsScroll.Reload(_tacticNames.Count);

        if (null == _tacticManager)
        {
            _tacticManager = Instantiate(_tacticManagerPerfab);
            _tacticManager.transform.SetParent(transform);
            _tacticManager.transform.localScale = Vector3.one;
            _tacticManager.transform.localPosition = new Vector3(79, 36, 0);
            _tacticManager.gameObject.SetActive(false);
        }
        if (GameManager.Instance.isHand)
        {
            _handAuto.transform.FindChild("Hand").GetComponent<Toggle>().isOn = true;
            _handAuto.transform.FindChild("Auto").GetComponent<Toggle>().isOn = false;
        }
        else
        {
            _handAuto.transform.FindChild("Hand").GetComponent<Toggle>().isOn = false;
            _handAuto.transform.FindChild("Auto").GetComponent<Toggle>().isOn = true;
        }
        **/

        //Attitude

        _gankJungleDrop.value = team._data.Gank_Jungle;
        _gankMidDrop.value = team._data.Gank_Mid - 1;
        _laneTopDrop.value = team._data.Attitude_Top;
        _laneMidDrop.value = team._data.Attitude_Mid;
        _laneBotDrop.value = team._data.Attitude_Bot;

        OnGankJungleChanged(_gankJungleDrop.value);
        OnGankMidChanged(_gankMidDrop.value);
        OnLaneTopChanged(_laneTopDrop.value);
        OnLaneMidChanged(_laneMidDrop.value);
        OnLaneBotChanged(_laneBotDrop.value);
}

    /**Tactics
    #region Tactics

    void onTacticChange(int value)
    {
        GameManager.Instance._game._tacticManager._currentTacticIndex = value;
        //模板战术不能编辑和删除

        if(GameManager.Instance._debugMode)
        {
            _btnDelete.interactable =true;
            _btnEdit.interactable = _btnDelete.interactable;
        }
        else
        {
            _btnDelete.interactable = value < GameManager.Instance._game._tacticManager._tactics.Count - GameManager.Instance._game._tacticManager.TemplateCount;
            _btnEdit.interactable = _btnDelete.interactable;
        }
        _tactics.captionText.ShowText(GameManager.Instance._game._tacticManager._tactics[value]._tacticName);
    }

    public void OnTacticSelected(GameObject item)
    {
        int value = int.Parse(item.name);
        GameManager.Instance._game._tacticManager._currentTacticIndex = value;

        if (GameManager.Instance._debugMode)
        {
            _btnDelete.interactable = true;
            _btnEdit.interactable = _btnDelete.interactable;
        }
        else
        {
            _btnDelete.interactable = value < GameManager.Instance._game._tacticManager._tactics.Count - GameManager.Instance._game._tacticManager.TemplateCount;
            _btnEdit.interactable = _btnDelete.interactable;
        }

        _tacticsScroll.Refresh();
    }

    void OnCreateClick()
    {
        UIManager.Instance.GetUI(UIModelName.Team, UIManager.CanvasType.normal).transform.SetAsLastSibling();
        _tacticManager.CreateTactic(OnCreateOrDeleteComplete);
    }

    void OnEditClick()
    {
        UIManager.Instance.GetUI(UIModelName.Team, UIManager.CanvasType.normal).transform.SetAsLastSibling();
        _tacticManager.EditTactic(GameManager.Instance._game._tacticManager._tactics, GameManager.Instance._game._tacticManager._currentTacticIndex, OnCreateOrDeleteComplete);
    }

    void OnDeleteClick()
    {
        UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"word.warning", string.Format(Language.Instance.GetText("word.mcm_SureToDeleteTacticChunk"), _tactics.options[_tactics.value].text), UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(DoDelete));
    }

    void DoDelete(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._tacticManager.DeleteUserTactic(GameManager.Instance._game._tacticManager._currentTacticIndex);

            OnCreateOrDeleteComplete(false);
        }
    }

    void OnCreateOrDeleteComplete(bool edit)
    {
        if (!edit)
        {
            _tacticNames = new List<string>();
            List<MobaTaskSequence> chunks = GameManager.Instance._game._tacticManager._tactics;
            Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
            dropData.options = new List<Dropdown.OptionData>();
            for (int i = 0; i < chunks.Count; i++)
            {
                _tacticNames.Add(Language.Instance.GetText(chunks[i]._tacticName));
                dropData.options.Add(new Dropdown.OptionData(chunks[i]._tacticName));
            }
            _tactics.ClearOptions();
            _tactics.AddOptions(dropData.options);

            int value = chunks.Count - GameManager.Instance._game._tacticManager.TemplateCount - 1;
            if (value < 0) value = 0;
            _tactics.value = value;

            _createLabel.SetActive(chunks.Count == GameManager.Instance._game._tacticManager.TemplateCount);
            //_btnEdit.interactable = chunks.Count > 0;

            _tacticsScroll.Reload(_tacticNames.Count);

            //模板战术不能编辑和删除
            if (GameManager.Instance._debugMode)
            {
                _btnDelete.interactable = true;
                _btnEdit.interactable = _btnDelete.interactable;
            }
            else
            {
                _btnDelete.interactable = value < GameManager.Instance._game._tacticManager._tactics.Count - GameManager.Instance._game._tacticManager.TemplateCount;
                _btnEdit.interactable = _btnDelete.interactable;
            }
        }
        else
        {
            _tactics.value = GameManager.Instance._game._tacticManager._currentTacticIndex;
        }
    }

    #endregion
    **/
}
