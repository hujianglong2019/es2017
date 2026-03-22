using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using TMPro;

public class UIClubAI : UIBase
{
    protected EMClub _club;
    protected UICenter _center;

    public UIClubIcon _icon;
    public Text _founded;
    public Image _nation;
    public Text _nationName;
    public Text _region;
    public Text _fans;
    public Text _reputation;
    public UIScrollView2 _rank;
    public UIScrollView2 _teams;
    public Button[] _teamBtns;

    protected List<EMClub> _rankClubs;

    private int _curTeamIndex = 0;

    protected override void Awake()
    {
        base.Awake();
        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.text = "word.club";
        _center.ShowTime(false);

        _rank.Init(new UIScrollView2.ItemUpdateDeleget(this.OnRankItem));
        _teams.Init(new UIScrollView2.ItemUpdateDeleget(this.OnTeamItem));
    }

    bool OnRankItem(bool init, int index, GameObject item)
    {
        if (init)
        {
            return false;
        }

        if (index >= _rankClubs.Count)
            return false;

        EMClub club = _rankClubs[index];

        item.name = index.ToString();

        if(_club._data.id == club._data.id)
            item.GetComponent<UIClubHomeRankItem>().Show(index, club,true);
        else item.GetComponent<UIClubHomeRankItem>().Show(index, club, false);

        return true;
    }

    bool OnTeamItem(bool init, int index, GameObject item)
    {
        if (init)
        {
            item.GetComponent<UIClubHomeTeamMemberItem>().Init(_teams);
            return false;
        }

        EMTeam team = GameManager.Instance._game.GetTeam(_club._data.teams[_curTeamIndex]);
        List<EMTeamMember> _members = team.GetAllTeamMember();

        if (index >= _members.Count)
        {
            item.SetActive(false);
            return false;
        }

        item.GetComponent<UIClubHomeTeamMemberItem>().Show(_members[index], index);
        item.SetActive(true);

        return true;
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ClubAI, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length <= 0)
            return;

        int id = int.Parse(argument[0].ToString());

        _rankClubs = new List<EMClub>();
        foreach (var it in GameManager.Instance._game._club)
        {
            _rankClubs.Add(it.Value);
        }

        _rankClubs.Sort((x, y) => y._data.reputation.CompareTo(x._data.reputation));

        RefreshTeamInfo(id);

        _rank.Reload(_rankClubs.Count);
        for (int i = 0; i < _rankClubs.Count; i++)
        {
            if (_club._data.id == _rankClubs[i]._data.id)
            {
                _rank.SetPosition(i);
                break;
            }
        }
    }

    public void ChangeTeamIndex(int i)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        for (int j = 0; j < _teamBtns.Length; j++)
        {
            if(i == j)
            {
                _teamBtns[j].interactable = false;
            }
            else
            {
                _teamBtns[j].interactable = true;
            }
        }

        _curTeamIndex = i;
        _teams.ReloadView();
        _teams.SelectedIndex = -1;
    }

    public void ShowTeam(GameObject go)
    {
        int index = int.Parse(go.name);
        RefreshTeamInfo(_rankClubs[index]._data.id);
    }

    void RefreshTeamInfo(int id)
    {
        _club = GameManager.Instance._game.GetClub(id);

        _icon.ShowIcon(_club);
        _founded.text = _club._data.founded.ToString();
        _nationName.text = _club._data.nation.ToString();
        _nation.sprite = ResourceManager.FindSprite("UI/nation", _club._data.nation.ToString());
        _region.text = _club._data.region.ToString();

        _fans.text = _club._data.Follower.ToString();
        _reputation.text = _club._data.reputation.ToString();

        for (int i = 0; i < _rankClubs.Count; i++)
        {
            if (_club._data.id == _rankClubs[i]._data.id)
            {
                _rank.SetPosition(i);
                break;
            }
        }

        for (int i = 0; i < _club._data.teams.Count; i++)
        {
            _teamBtns[i].gameObject.SetActive(true);
            _teamBtns[i].GetComponentInChildren<Text>().text = GameManager.Instance._game.GetTeam(_club._data.teams[i])._data.game.ToString();
        }
        for (int i = _club._data.teams.Count; i < 2; i++)
        {
            _teamBtns[i].gameObject.SetActive(false);
        }


        _teams.Reload(10);
        ChangeTeamIndex(0);
    }
}
