using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
 
public class MobaUIPlayerInfo : MonoBehaviour
{
    public bool _update = true;

    public Color[] _bleed_color;
    public Color[] _bg_color1;
    public Color[] _bg_color2;

    public Image _bg1;
    public Image _bg2;

    public UITeamMemberHead _head;
    public Image _playerIcon;
    public UICareerChampionItem _championDetail;
    public Image _champion;

    public Text _playerName;
    public Image _imgHp;

    public Text _level;
    public Text _levelSimple;
    public Text _position;

    public Text _tips;
    public Text _eco;
   
    public RectTransform _deadEffect;
    public Text _deadWaitTime;

    public Text _kill;
    public Text _assist;
    public Text _dead;

    public RectTransform _spirit;
    public RectTransform _stress;

    public Image _selected;

    public int _team;
    public int _playerIndex;

    private MobaCorePlayer _player;

    void Awake()
    {
        EventTriggerListener.Get(this.gameObject).onClick = PlayerSeleted;
        Selected(false);

        //_imgHp.color = _bleed_color[_team];
        //_bg1.color = _bg_color1[_team];
        //_bg2.color = _bg_color2[_team];

        ShowTips("");
    }

    public void GameInit(MobaCorePlayer player, bool onlyUIShow = false)
    {
        //if (MobaGame.Exists)
        {
            _player = player;

            if(!onlyUIShow)
                _player.OnKillPlayer = (Action<MobaCorePlayer, MobaCorePlayer>)Action.Combine(_player.OnKillPlayer, new Action<MobaCorePlayer, MobaCorePlayer>(OnKillAction));

            if(null != _head)
                _head.Show(player._teamMember);

            if (_player.ChessMode)
            {
                if (null != player._teamMember._role)
                {
                    if (null != _playerIcon)
                        _playerIcon.sprite = player._teamMember._role.GetRoleHeadImage();
                    _playerName.text = player._teamMember._role._nickName;

                    _spirit.localScale = new Vector3(player._spirit / player._spiritLimit, 1, 1);
                    _stress.localScale = new Vector3(1, player._stress / player._stressLimit, 1);
                }

                CfgChampionNew champ = _player._mobaPlayerChampionNew._champion;

                if (null != _champion)
                {
                    _champion.sprite = champ._image;
                }

                if (null != _championDetail)
                    _championDetail.Show(champ.ID, _player._teamMember.GetHeroSkillLevel((int)champ.ID));

                if (_player.MaxHp() > 0)
                {
                    _imgHp.transform.localScale = new Vector3(_player.CurrentHp / _player.MaxHp(), 1, 1);
                }
                else
                    _imgHp.transform.localScale = Vector3.one;

                if (null != _level)
                    _level.text = "LV" + _player.GetLevel().ToString();
                if (null != _levelSimple)
                    _levelSimple.text = _player.GetLevel().ToString();

                _eco.text = ((int)_player.GoldHave).ToString();
            }
            else
            {
                LuaManager.CfgChampions champ = _player._mobaPlayerChampion._champion;
                _champion.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", champ.image, Vector2.zero);
                _champion.name = champ.id.ToString();

                _playerName.text = player.GetPlayerName();
                _imgHp.transform.localScale = new Vector3(player.CurrentHp / player.MaxHp(), 1, 1);
                _imgHp.color = _bleed_color[1 - player._side];
                _bg1.color = _bg_color1[1 - player._side];
                _bg2.color = _bg_color2[1 - player._side];

            }

            _position.text = player._playerPositionStr;
        }
    }

    void Update()
    {
        if (!_update)
            return;

        if(MobaGame.Exists && _player!=null)
        {
            _imgHp.transform.localScale = new Vector3(_player.CurrentHp / _player.MaxHp(), 1, 1);
            if (null != _level)
                _level.text = "LV"+ _player.GetLevel().ToString();
            if(null != _levelSimple)
                _levelSimple.text = _player.GetLevel().ToString();

            _kill.text = _player._playerStatistics.kill.ToString();
            _assist.text = _player._playerStatistics.assist.ToString();
            _dead.text = _player._playerStatistics.dead.ToString();

            _eco.text = ((int)_player.GoldHave).ToString();

            if(null != _player._teamMember._role)
            {
                _spirit.localScale = new Vector3(_player._spirit / _player._spiritLimit, 1, 1);
                _stress.localScale = new Vector3(1, _player._stress / _player._stressLimit, 1);
            }

            if (_player.CurrentHp <= 0 && _player._deadNeedTickCount >= 0)
            {
                _deadWaitTime.text = (_player._deadNeedTickCount * MobaGame.Instance.PerTickTime).ToString();
                Utility.SetActive(_deadEffect.gameObject, true);
            }
            else
            {
                Utility.SetActive(_deadEffect.gameObject, false);
            }

        }
    }

    void ShowTips(string text)
    {
        _tips.text = text;
    }

    public void PlayerSeleted(GameObject obj)
    {
        if(MobaUIController.Instance._careerMode)
        {
            Debug.Log("TODO open detail window...");
            return;
        }

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        for(int i=0;i<MobaGame.Instance.GetTeams().Length;i++)
        {
            for(int j=0;j< MobaGame.Instance.GetTeam(i)._players.Length;j++)
            {
                MobaGame.Instance.GetPlayerRender(i, j).UISelected(false);
            }
        }

        MobaGame.Instance.GetPlayerRender(_team, _playerIndex).UISelected(true);
         
        foreach (var playinfo in MobaUIMain.Instance._uiPlayerInfo1)
        {
            if(playinfo!=null)
                playinfo.Selected(false);
        }

        foreach (var playinfo in MobaUIMain.Instance._uiPlayerInfo2)
        {
            if (playinfo != null)
                playinfo.Selected(false);
        }

        Selected(true);
        MobaUIMain.Instance.ShowAblility(MobaGame.Instance.GetTeam(_team)._side, MobaGame.Instance.GetPlayer(_team, _playerIndex));
    }

    void Selected(bool value)
    {
        _selected.gameObject.SetActive(value);
        if (value)
        {
            MobaUIMain.Instance.ShowAblility(MobaGame.Instance.GetTeam(_team)._side, MobaGame.Instance.GetPlayer(_team, _playerIndex));
        }
    }

    public void OnKillAction(MobaCorePlayer killer, MobaCorePlayer beKilled)
    {
        if (gameObject.activeInHierarchy)
        {
            StopCoroutine("KillStatLogger");
            StartCoroutine("KillStatLogger");
        }
        else
        {
            ShowKillLog();
            ShowKillLogExtro();
        }
    }

    IEnumerator KillStatLogger()
    {
        float time = 0;
        if(ShowKillLog())
        { 
            time = 2;
        }

        yield return new WaitForSeconds(time);

        ShowKillLogExtro();
        yield break;

    }

    bool ShowKillLog()
    {
        MobaCorePlayer killer = _player;

        string text = "";
        /*
          第一滴血 First Blood，
          双杀 Double Kill，
          三连杀 Trible Kill ，
          四连杀 Quadra Kill，
          五连杀 Penta Kill ，
          ace团灭，
       */

        if (killer._multiKilledList.Count == 1)
        {
            bool fristBleed = true;
            foreach (var t in killer._game._teams)
            {
                if (t._statistics._kills > 0)
                {
                    fristBleed = false;
                    break;
                }

            }
            if (fristBleed)
                text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.FIRSTBLOOD");
        }
        else if (killer._multiKilledList.Count == 2)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.DOUBLEKILL");
        }
        else if (killer._multiKilledList.Count == 3)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.TRIBLEKILL");
        }
        else if (killer._multiKilledList.Count == 4)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.QUADRAKILL");
        }
        else if (killer._multiKilledList.Count == 5)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.PENTAKILL");
        }

        if (text != "")
        {
            ShowTips(text);
            return true;
        }

        return false;
    }

    void ShowKillLogExtro()
    {
        MobaCorePlayer killer = _player;

        string text = "";

/*
 3个 大杀特杀 
 4个 主宰比赛 
 5个 暴走
 6个 无人能挡
 7个 接近神了
 8个 超神

 Killing Spree大杀特杀 ，  （is  on ）
 rampage 接近暴走，
 Unstoppable 无人能挡了，
 dominating 主宰比赛，
 Godlike 接近神了，
 Legendary 超神，

*/

        if (killer._killedList.Count == 3)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.KILLINGSPREE");
        }
        else if (killer._killedList.Count == 4)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.RAMPAGE");
        }
        else if (killer._killedList.Count == 5)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.UNSTOPPABLE");
        }
        else if (killer._killedList.Count == 6)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.DOMINATING");
        }
        else if (killer._killedList.Count == 7)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.GODLIKE");
        }
        else if (killer._killedList.Count >= 8)
        {
            text = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.LEGENDARY");
        }

        if (text != "")
            ShowTips(text);
    }

    public void ShowDetial()
    {
        List<int> ids = new List<int>();
        for(int i=0;i< _player.Team._players.Length;i++)
        {
            ids.Add(_player.Team._players[i]._teamMember._data.id);
        }

        List<int> idsOppent = new List<int>();
        for (int i = 0; i < _player._game._teams[_player._sideD]._players.Length; i++)
        {
            idsOppent.Add(_player._game._teams[_player._sideD]._players[i]._teamMember._data.id);
        }

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.moba_top, _player._teamMember._data.id, ids, idsOppent,true,null);
        (UIManager.Instance.GetUI(UIModelName.CareerTeamMember, UIManager.CanvasType.moba_top) as UICareerTeamMember).OnChangeToHeroClick();
    }
}
