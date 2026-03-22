using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticLineupSelect : MonoBehaviour
{
    protected List<EMTeamMember> _members;
    protected int _currentPlayerIndex;

    public bool _showDetail = true;
 
    public Button _player;
    protected List<Button> _playerList;

    public Color _selfColor;
    public Color _startColor;
    public Color _benchColor;
    public Color _noRegisterColor = new Color(1, 0.3f, 0.3f, 1);
    public int _dy;

    public class OnLineupSelectChanged : UnityEvent<int> { }
    public OnLineupSelectChanged OnSelectChanged = new OnLineupSelectChanged();

    private bool _checkRegister = false;

    void Awake()
    {
        _playerList = new List<Button>();
        _playerList.Add(_player);

        for(int i=1;i<30;i++)
        {
            Button b = GameObject.Instantiate(_player);
            b.GetComponent<RectTransform>().SetParent(_player.transform.parent, false);
            b.GetComponent<RectTransform>().localScale = Vector3.one;

            Vector2 pos = _player.GetComponent<RectTransform>().anchoredPosition;
            Vector2 rect = _player.GetComponent<RectTransform>().sizeDelta;
            b.GetComponent<RectTransform>().anchoredPosition = new Vector2(pos.x,pos.y+ _dy*rect.y*i);
            _playerList.Add(b);
        }

        for(int i=0;i< _playerList.Count;i++)
        {
            _playerList[i].name = i.ToString();
            _playerList[i].gameObject.SetActive(false);
            EventTriggerListener.Get(_playerList[i].gameObject).onClick = OnPlayerSelceted;
        }

        EventTriggerListener.Get(this.gameObject).onEnter = OnEnter;
        EventTriggerListener.Get(this.gameObject).onExit = OnExit;

        this.gameObject.SetActive(false);
    }

    void OnEnter(GameObject obj)
    {

    }

    void OnExit(GameObject obj)
    {
        gameObject.SetActive(false);
    }

   /* void OnLineupSelectChanged(int index)
    {
        if (index >= _team._data.members.Count)
            return;

        FpsTacticData tacticData = _team._data.fpsLineupData._fpsTactics[_tacticDropdown._currentTacticId];
        _instructionPlayer.Show(_lineUp._currentPlayerIndex, tacticData);
    }*/

    void OnPlayerSelceted(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int index = int.Parse(obj.name);
        OnSelectChanged.Invoke(index);

        if (_showDetail)
        {
            Show(_currentPlayerIndex, GameManager.Instance._game.GetTeam(_members[0]._data.teamId).GetAllTeamMember(), _checkRegister);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, GameManager.Instance._game.GetTeam(_members[0]._data.teamId)._data.members[_currentPlayerIndex]);
        }
    }

    public void Show(int currentPlayerIndex,List<EMTeamMember> members, bool checkRegister = false)
    {
        this.gameObject.SetActive(true);

        _members = members;
        _currentPlayerIndex = currentPlayerIndex;
        _checkRegister = checkRegister;

        for (int i = 0; i < _playerList.Count; i++)
        {
            _playerList[i].gameObject.SetActive(false);
        }

        float h = 0;
        for (int i=0;i< _members.Count;i++)
        {
            _playerList[i].transform.GetChild(0).GetComponent<Text>().text = _members[i]._data.nickName;

            if(_members[i]._data.game == EMGameType.FPS)
                _playerList[i].transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.CONFIG.POSITION_FPS."+_members[i]._data.position[0].ToUpper());
            else if (_members[i]._data.game == EMGameType.MOBA)
                _playerList[i].transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.CONFIG.POSITION_MOBA." + _members[i]._data.position[0].ToUpper());

            _playerList[i].gameObject.SetActive(true);
            h += _playerList[i].GetComponent<RectTransform>().sizeDelta.y;

            Vector2 pos = _player.GetComponent<RectTransform>().anchoredPosition;
            Vector2 rect = _player.GetComponent<RectTransform>().sizeDelta;
            _playerList[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(pos.x, pos.y - _dy*rect.y * i);

            if(i<5)
                _playerList[i].GetComponent<Image>().color = _startColor;
            else _playerList[i].GetComponent<Image>().color = _benchColor;

            if (i == _currentPlayerIndex)
            {
                _playerList[i].transform.GetChild(0).GetComponent<Text>().color = _selfColor;
                _playerList[i].transform.GetChild(1).GetComponent<Text>().color = _selfColor;
            }
            else
            {
                _playerList[i].transform.GetChild(0).GetComponent<Text>().color = Color.white;
                _playerList[i].transform.GetChild(1).GetComponent<Text>().color = Color.white;
            }

            //if (checkRegister)
            //{
            //    if (null != GameManager.Instance._game._registerMembers)
            //    {
            //        List<int> register = GameManager.Instance._game._registerMembers[(int)_members[i]._data.game];
            //        if (null != register && register.Count > 0)
            //        {
            //            if (!register.Contains(_members[i]._data.id))
            //            {
            //                _playerList[i].GetComponent<Image>().color = _noRegisterColor;
            //                _playerList[i].transform.GetChild(0).GetComponent<Text>().text += "(" + Language.Instance.GetText("word.noregister") + ")";
            //            }
            //        }
            //    }
            //}
        }

        this.GetComponent<RectTransform>().sizeDelta = new Vector2(this.GetComponent<RectTransform>().sizeDelta.x, h);
    }
}
