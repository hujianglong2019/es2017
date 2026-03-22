using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UITeamTacticFPSLineup : MonoBehaviour
{
    protected EMTeam _team;
    public int _currentPlayerIndex;
    protected bool _isT;

    public RectTransform _select;

    public UITeamTacticFPSLineupItem _lineupPlayer;
    [HideInInspector]
    public List<UITeamTacticFPSLineupItem> _lineupPlayerList;

    public UITeamTacticLineupSelect _selectPlayer;

    public GameObject _positionDebufferHint;

    protected UITeamTacticFPSInstructionPlayer _playerSetting;


    private bool _init = false;

    void Init()
    {
        if(!_init)
        {
            _init = true;

            _lineupPlayerList = new List<UITeamTacticFPSLineupItem>();
            _lineupPlayer.name = "0";
            _lineupPlayerList.Add(_lineupPlayer);

            for(int i=1;i<5;i++)
            {
                UITeamTacticFPSLineupItem item = GameObject.Instantiate(_lineupPlayer);
                item.GetComponent<RectTransform>().SetParent(_lineupPlayer.transform.parent);
                item.name = i.ToString();
                Vector2 pos = _lineupPlayer.GetComponent<RectTransform>().anchoredPosition;
                Vector2 rect = _lineupPlayer.GetComponent<RectTransform>().sizeDelta;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(pos.x + (rect.x + 10) * i, pos.y);
                item.GetComponent<RectTransform>().localScale = Vector3.one;
                item.gameObject.SetActive(false);
                _lineupPlayerList.Add(item);
            }

            for(int i=0;i< _lineupPlayerList.Count;i++)
            {
                _lineupPlayerList[i]._btnChangeLineup.gameObject.name = i.ToString();
                EventTriggerListener.Get(_lineupPlayerList[i]._btnChangeLineup.gameObject).onClick += OnSelectLineupPlayer;
                EventTriggerListener.Get(_lineupPlayerList[i]._btnChangeLineup.gameObject).onClick += OnSelectLineupPlayerHead;
                EventTriggerListener.Get(_lineupPlayerList[i].gameObject).onClick = OnSelectLineupPlayerHead;
            }

            _selectPlayer.gameObject.SetActive(true);

            //_playerSetting = Instantiate((Resources.Load("UIPrefabs/Team/UITeamPlayerInstructionSetting") as GameObject).GetComponent<UITeamTacticFPSInstructionPlayer>());
            //_playerSetting.transform.SetParent(transform.parent);
            //_playerSetting.transform.SetAsFirstSibling();
            //_playerSetting.GetComponent<RectTransform>().anchoredPosition = new Vector2(-380.5f, 3.6f);
        }
    }

    void Awake()
    {
        Init();
    }

    void Start()
    {
        _selectPlayer.gameObject.SetActive(false);
    }

    void OnSelectLineupPlayerHead(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int index = int.Parse(obj.name);
        Show(_team, index, _isT);
        _select.anchoredPosition = _lineupPlayerList[index].GetComponent<RectTransform>().anchoredPosition;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _team._data.members[index]);
    }

    void OnSelectLineupPlayer(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        RectTransform target = _selectPlayer.GetComponent<RectTransform>();
        target.SetParent(obj.GetComponent<RectTransform>(),false);
        target.anchoredPosition = Vector2.zero;
        _selectPlayer.gameObject.SetActive(true);
        _selectPlayer.OnSelectChanged.RemoveAllListeners();
        _selectPlayer.OnSelectChanged.AddListener(OnSelectPlayerChanged);
        int index = int.Parse(obj.name);
        Show(_team, index, _isT);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _team._data.members[index]);
        _selectPlayer.Show(index, _team.GetAllTeamMember());
    }

    void OnSelectPlayerChanged(int playerIndex)
    {
        if (playerIndex >= _team._data.members.Count)
            return;

        int memberId = _team._data.members[playerIndex];
        int lastMenberId = _team._data.members[_currentPlayerIndex];

        _team._data.members[_currentPlayerIndex] = memberId;
        _team._data.members[playerIndex] = lastMenberId;

        Show(_team, _currentPlayerIndex, _isT);
    }

    public void Show(EMTeam team, int selectedPlayerIndex, bool ist)
    {
        Init();

        _isT = ist;
        _team = team;
        _currentPlayerIndex = selectedPlayerIndex;

        for (int i = 0; i < 5; i++)
        {
            _lineupPlayerList[i].gameObject.SetActive(false);
        }

        bool positionDebuffer = false;

        for (int i = 0; i < 5; i++)
        {
            if (i >= _team._data.members.Count)
                break;

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(_team._data.members[i]);

            bool debuffer = false;
            if(selectedPlayerIndex == i)
            {
                debuffer = _lineupPlayerList[i].Show(i, member, _isT, true);
                //_playerSetting.Show(_team._data.fpsLineupData.PositionSetitng[(EMGamePositionFPS)i]);
            }
            else
                debuffer = _lineupPlayerList[i].Show(i, member, _isT, false);

            if (debuffer)
                positionDebuffer = true;

            _lineupPlayerList[i].gameObject.SetActive(true);
        }

        _positionDebufferHint.SetActive(positionDebuffer);
    }
}
