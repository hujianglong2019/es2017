using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UICommunicationTrain : UIBase
{
    public class MemberSelectData
    {
        public bool selected;
        public List<string> hero;

        public MemberSelectData()
        {
            selected = false;
            hero = new List<string>();
        }
    }

    public UIScalePanel _playerScalePanel;
    public UICommunicationTrainPlayerItem _playerTemplate;
    public int _playerAmountPerLine;
    public float _playerGapHorizontal, _playerGapVertical;
    public Toggle _selectionTemplate;
    public float _selectionGap = 30;

    public Text _textPosition, _textHero;

    public Button _confirmBtn;
    public Button _cancelBtn;
    public Button _refuseBtn;

    private EMTeam _selfTeam, _opTeam;
    private List<UICommunicationTrainPlayerItem> _players;
    private List<Toggle> _selections;
    private EMCommunication.CommunicationTrain _trainData;

    private int _time, _endurance;
    private Dictionary<int, MemberSelectData> _members;
    private UICenter _center;
    private bool _init;
    
    void Init()
    {
        if(!_init)
        {
            RectTransform template = _selectionTemplate.GetComponent<RectTransform>();
            _selections = new List<Toggle>();
            for (int i = 0; i < LuaManager.Instance._cfgCommunicationTrain.Count; i++)
            {
                if (i >= _selections.Count)
                {
                    Toggle toggle = Instantiate(_selectionTemplate);
                    toggle.transform.SetParent(template.parent);
                    toggle.transform.localPosition = Vector3.zero;
                    toggle.transform.localScale = Vector3.one;
                    toggle.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + (_selectionGap + template.sizeDelta.x) * i, template.anchoredPosition.y);
                    _selections.Add(toggle);
                }
                _selections[i].onValueChanged.AddListener(OnSelectionChanged);
                _selections[i].transform.Find("Time").GetComponent<Text>().text = LuaManager.Instance._cfgCommunicationTrain[i].trainDay + " " + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAY");
                int endurance = LuaManager.Instance._cfgCommunicationTrain[i].enduranceCost;
                RectTransform enduranceRect = _selections[i].transform.Find("frontItem").GetComponent<RectTransform>();
                RectTransform enduranceIcon = _selections[i].transform.Find("enduranceBar").GetComponent<RectTransform>();
                if (endurance % 2 != 0)
                {
                    enduranceRect.anchoredPosition = new Vector2(10, -50);
                    for (int j = 1; j < endurance; j++)
                    {
                        RectTransform newEndurance = Instantiate(enduranceRect);
                        newEndurance.SetParent(enduranceRect.parent);
                        newEndurance.localScale = Vector3.one;
                        newEndurance.anchoredPosition = new Vector2(15 * ((j - 1) / 2 + 1) * (j % 2 != 0 ? -1 : 1) +10, -50);
                        if (j == endurance - 2)
                            enduranceIcon.anchoredPosition = new Vector2(newEndurance.anchoredPosition.x - 17.5f, -49);
                    }
                }
                else
                {
                    enduranceRect.anchoredPosition = new Vector2(2.5f, -50);
                    for (int j = 1; j < endurance; j++)
                    {
                        RectTransform newEndurance = Instantiate(enduranceRect);
                        newEndurance.SetParent(enduranceRect.parent);
                        newEndurance.localScale = Vector3.one;
                        newEndurance.anchoredPosition = new Vector2((7.5f + j / 2 * 15) * (j % 2 == 0 ? -1 : 1) + 10, -50);
                        if (j == endurance - 2)
                            enduranceIcon.anchoredPosition = new Vector2(newEndurance.anchoredPosition.x - 17.5f, -49);
                    }
                }
            }
            _selectionTemplate.gameObject.SetActive(false);
            _init = true;
        }
    }

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.SCRIMMGE.SCRIMMAGE");
        _center.ShowTime(false);

        _cancelBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _refuseBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnRefuse);
    }

    protected override void Update()
    {
        base.Update();

        bool enable = false;
        if (null != _members)
        {
            foreach (var item in _members)
            {
                if(item.Value.selected)
                {
                    enable = true;
                    break;
                }
            }
        }
        _confirmBtn.interactable = enable;
    }

    public void SelectMember(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _members[index].selected = !_members[index].selected;
        
        ShowMembers();
    }

    void BtnRefuse()
    {
        _trainData._state = EMCommunication.CommunicationTrainState.Refused;
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationTrain, UIManager.CanvasType.normal);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationTrain, UIManager.CanvasType.normal);
    }

    public void Confirm()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        _trainData._state = EMCommunication.CommunicationTrainState.Doing;
        _trainData._time = _time;
        _trainData._members = new List<int>();
        foreach (var item in _members)
        {
            if (item.Value.selected)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(_selfTeam._data.members[item.Key]);
                member.AddEndurance(-_endurance);
                int pos = 0;
                if (member._data.game == EMGameType.MOBA)
                    pos = (int)member.MobaPosition;
                else
                    pos = (int)member.FpsPositon[0];
                GameManager.Instance._game._trainingManager.AddQuickTrainingData(_selfTeam._data.members[item.Key], pos, _opTeam._data.clubId, _trainData, _time, item.Value.hero);
                _trainData._members.Add(member._data.id);
            }
        }

        UIManager.Instance.RefreshActiveUI();
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationTrain, UIManager.CanvasType.normal);
    }

    public void Record()
    {
        for (int i = 0; i < 5; i++)
        {
            List<string> record = GameManager.Instance._game._trainingManager._playerQuickTrainingRecord[i];
            if (null != record)
            {
                _members[i].selected = true;
                _members[i].hero = Utility.Clone(record);
            }
        }

        ShowMembers();
    }

    public override void Open(params object[] argument)
    {
        Init();

        if(null == _players)
        {
            _players = new List<UICommunicationTrainPlayerItem>();
            _playerTemplate.gameObject.SetActive(false);
        }

        _trainData = argument[0] as EMCommunication.CommunicationTrain;

        if (!_trainData._beRead)
        {
            _trainData._beRead = true;
            UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().UpdateUnreadCount();
        }

        _textPosition.text = string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TRAIN_POSITION"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + ((EMGamePositionMoba)_trainData._trainPosition).ToString()));
        _textHero.text = string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.HERO_TRAIN"), Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + _trainData._trainHero.ToString()));

        base.Open(argument);

        EMClub club = GameManager.Instance._game.GetClub(_trainData._club);
        _selfTeam = GameManager.Instance._game.GetPlayerTeam();
        foreach (var item in club._data.teams)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(item);
            if (null != team && team._data.game == _selfTeam._data.game)
                _opTeam = team;
        }

        _time = LuaManager.Instance._cfgCommunicationTrain[0].trainDay;
        _endurance = LuaManager.Instance._cfgCommunicationTrain[0].enduranceCost;

        _members = new Dictionary<int, MemberSelectData>();
        for(int i = 0; i < _selfTeam._data.members.Count; i ++)
        {
            _members.Add(i, new MemberSelectData());
        }

        _selections[0].isOn = true;

        ShowMembers();
    }

    public override void Reopen()
    {
        base.Reopen();

        _members = new Dictionary<int, MemberSelectData>();
        for (int i = 0; i < _selfTeam._data.members.Count; i++)
        {
            _members.Add(i, new MemberSelectData());
        }

        _selections[0].isOn = true;

        ShowMembers();
    }

    public void ShowMembers()
    {
        for (int i = 0; i < _selfTeam._data.members.Count; i++)
        {
            if(i >= _players.Count)
            {
                UICommunicationTrainPlayerItem item = Instantiate(_playerTemplate);
                RectTransform template = _playerTemplate.GetComponent<RectTransform>();
                item.transform.SetParent(template.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                _players.Add(item);
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + (template.sizeDelta.x + _playerGapHorizontal) * ((_players.Count - 1) % _playerAmountPerLine), template.anchoredPosition.y - (template.sizeDelta.y + _playerGapVertical) * ((_players.Count % _playerAmountPerLine == 0) ? _players.Count / _playerAmountPerLine - 1 : _players.Count / _playerAmountPerLine));
            }
            MemberSelectData data = _members[i];
            if(data.selected)
            {
                if (GameManager.Instance._game.GetTeamMember(_selfTeam._data.members[i]).enduranceCurrent < _endurance)
                    data.selected = false;
            }
            _players[i].Show(_selfTeam._data.members[i], _endurance, data.selected, data.hero);
            _players[i].gameObject.name = i.ToString();
        }
        for(int i = _selfTeam._data.members.Count; i < _players.Count; i ++)
        {
            Utility.SetActive(_players[i].gameObject, false);
        }

        _playerScalePanel._heightShow = 50 + (int)((_selfTeam._data.members.Count / _playerAmountPerLine + (_selfTeam._data.members.Count % _playerAmountPerLine == 0 ? 0 : 1)) * (_playerTemplate.GetComponent<RectTransform>().sizeDelta.y + _playerGapVertical));
        _playerScalePanel.ReSetPanel(!_playerScalePanel._show);
    }

    void OnSelectionChanged(bool value)
    {
        if(value)
        {
            for (int i = 0; i < _selections.Count; i++)
            {
                if(_selections[i].isOn)
                {
                    _time = LuaManager.Instance._cfgCommunicationTrain[i].trainDay;
                    _endurance = LuaManager.Instance._cfgCommunicationTrain[i].enduranceCost;
                    ShowMembers();
                    break;
                }
            }
        }
    }
}
