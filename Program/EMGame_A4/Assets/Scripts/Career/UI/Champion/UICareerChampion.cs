using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using DG.Tweening;

public class UICareerChampion : UICareerBase
{
    public class ChampionKeyLevel
    {
        public int _level;
        public List<CfgChampionNew.KeyValueBuff> _buffs;

        public ChampionKeyLevel(int level)
        {
            _level = level;
            _buffs = new List<CfgChampionNew.KeyValueBuff>();
        }
    }

    public Image _bg;
    public UICareerChampionDetail _detail;
    public UIScrollViewLayoutGroup _level, _eco, _collocation;

    public GameObject _buttons, _basePanel, _btnBase, _btnBattle,_btnExchangeHero;
    public UICareerChampionBattleInfo _battlePanel;

    [HideInInspector]
    public CfgChampionNew _cfg;
    protected MobaCorePlayer _player;
    protected List<ChampionKeyLevel> _keyLevels;

    public override void Open(params object[] argument)
    {
        uint hero = 0;
        _player = null;
        try
        {
            if (argument.Length > 0)
                hero = (uint)argument[0];

            if (argument.Length > 1)
                _player = (MobaCorePlayer)argument[1];
        }
        catch (Exception e)
        {

        }

        base.Open(argument);

        Utility.SetActive(_bg.gameObject, false);

        if (hero > 0)
            Show(hero);

        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

        if (_player!=null && EMMobaWarChessManager.Exists && EMMobaWarChessManager.Instance.gameObject.activeSelf)
            EMMobaWarChessManager.Instance._render.ShowBlurEffect(true);

        if (_canvasType == UIManager.CanvasType.moba_top)
        {
            if (UITeamDetailsDynamicManager.Instance._battleNew.gameObject.activeSelf)
            {
                UITeamDetailsDynamicManager.Instance._battleNew.transform.localScale = Vector3.zero;
            }
            else
            {
                MobaGame.Instance.ShowBlurEffect(true);
                MobaGame.Instance._bPlay = false;
                MobaUIController.Instance.gameObject.SetActive(false);
            }
        }
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        this.GetComponent<CanvasGroup>().alpha = 0F;

        if (null != _player && EMMobaWarChessManager.Exists &&  EMMobaWarChessManager.Instance.gameObject.activeSelf)
        {
            EMMobaWarChessManager.Instance._render.ShowBlurEffect(false);
        }

        if(_canvasType == UIManager.CanvasType.moba_top)
        {
            if (UITeamDetailsDynamicManager.Instance._battleNew.gameObject.activeSelf)
            {
                UITeamDetailsDynamicManager.Instance._battleNew.transform.localScale = Vector3.one;
            }
            else
            {
                MobaGame.Instance.ShowBlurEffect(false);
                MobaGame.Instance._bPlay = true;
                MobaUIController.Instance.gameObject.SetActive(true);
            }
        }
    }

    protected override void ShowBottomBar()
    {
        if (null == _player)
        {
            base.ShowBottomBar();
            Utility.SetActive(_buttons, false);
            Utility.SetActive(_btnExchangeHero, true);
        }
        else
        {
            Utility.SetActive(_buttons, true);
            Utility.SetActive(_btnExchangeHero, false);
        }
    }

    protected override void HideBottomBar()
    {
        if (null == _player)
            base.HideBottomBar();
    }

    void Show(uint hero)
    {
        if (null != _player && null != _player.GetRole())
        {
            _cfg = _player._mobaPlayerChampionNew._champion;
            _battlePanel.Show(_player.GetRole());
            Utility.SetActive(_basePanel, false);
            Utility.SetActive(_btnBase, true);
            Utility.SetActive(_btnBattle, false);
        }
        else
        {
            _cfg = GameManager.Instance._careerGame._championManager.GetChampion(hero);
            _battlePanel.Hide();
            Utility.SetActive(_basePanel, true);
            Utility.SetActive(_btnBase, false);
            Utility.SetActive(_btnBattle, false);
        }
        if(null != _cfg)
        {
            if(_cfg._bgImage!=null && _bg!=null)
            {
                Utility.SetActive(_bg.gameObject, true);
                _bg.sprite = _cfg._bgImage;
            }
         
            _detail.Show(_cfg);

            _keyLevels = new List<ChampionKeyLevel>();

            foreach (var item in _cfg._keyLevel)
            {
                ChampionKeyLevel data = _keyLevels.Find((n => (n._level == item._key)));
                if (data == null)
                {
                    data = new ChampionKeyLevel(item._key);
                    _keyLevels.Add(data);
                }
                data._buffs.Add(item);
            }

            _level.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnLevelItemUpdate), _keyLevels.Count);
            _eco.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnEcoItemUpdate), _cfg._keyECO.Count);
            _collocation.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnCollocationItemUpdate), _cfg._relationTeam.Count + _cfg._relationFight.Count);
        }
    }

    bool OnLevelItemUpdate(int index , GameObject item)
    {
        if (index >= _keyLevels.Count)
            return false;

        item.GetComponent<UICareerChampionLevelItem>().Show(_keyLevels[index]._buffs, null == _player ? 0 : _player._mobaPlayerChampionNew.Level);

        return true;
    }

    bool OnEcoItemUpdate(int index, GameObject item)
    {
        if (index >= _cfg._keyECO.Count)
            return false;

        item.GetComponent<UICareerChampionEcoItem>().Show(_cfg._keyECO[index], null == _player ? 0 : (int)_player.GoldHave);

        return true;
    }

    bool OnCollocationItemUpdate(int index, GameObject item)
    {
        if (index >= _cfg._relationTeam.Count + _cfg._relationFight.Count)
            return false;

        if(index < _cfg._relationTeam.Count)
            item.GetComponent<UICareerChampionCollocationItem>().Show(_cfg._relationTeam[index], true, _player);
        else
            item.GetComponent<UICareerChampionCollocationItem>().Show(_cfg._relationFight[index - _cfg._relationTeam.Count], false, _player);

        return true;
    }

    public void OnLeftMemberClick()
    {
        if (null == _player)
            return;

        if (MobaGame.Exists)
        {
            int index = (int)_player._playerPosition;
            if (null != _player.mobaEvent && _player.mobaEvent._state == MobaEvent.State.Ready)
            {
                if (_player.mobaEvent._team == _player._side)
                {
                    if (_player.mobaEvent._membersAttack.Count <= 1)
                        return;

                    for (int i = 0; i < _player.mobaEvent._membersAttack.Count; i++)
                    {
                        if (index == (int)_player.mobaEvent._membersAttack[i])
                        {
                            index = i;
                            break;
                        }
                    }

                    index--;
                    if (index < 0) index = _player.mobaEvent._membersAttack.Count - 1;
                    index = (int)_player.mobaEvent._membersAttack[index];
                }
                else
                {
                    if (_player.mobaEvent._membersDefence.Count <= 1)
                        return;

                    for (int i = 0; i < _player.mobaEvent._membersDefence.Count; i++)
                    {
                        if (index == (int)_player.mobaEvent._membersDefence[i])
                        {
                            index = i;
                            break;
                        }
                    }

                    index--;
                    if (index < 0) index = _player.mobaEvent._membersDefence.Count - 1;
                    index = (int)_player.mobaEvent._membersDefence[index];
                }
            }
            else
            {
                index--;
                if (index < 0)
                    index = 4;
            }

            _player = _player.Team._players[index];
        }
        else
        {
            List<EMMobaWarChessRole> roles = new List<EMMobaWarChessRole>();
            foreach(var role in EMMobaWarChessManager.Instance._roles)
            {
                if (role._player._side == _player._side)
                    roles.Add(role);
            }

            if (roles.Count <= 1)
                return;
            else
            {
                int index = 0;
                for (int i = 0; i < roles.Count; i++)
                {
                    if(roles[i]._player._playerPosition == _player._playerPosition)
                    {
                        index = i;
                        break;
                    }
                }
                index--;
                if (index < 0)
                    index = roles.Count - 1;

                _player = roles[index]._player;
            }
        }

        Show(_player._mobaPlayerChampionNew._champion.ID);
    }

    public void OnRightMemberClick()
    {
        if (null == _player)
            return;

        if (MobaGame.Exists)
        {
            int index = (int)_player._playerPosition;
            if (null != _player.mobaEvent && _player.mobaEvent._state == MobaEvent.State.Ready)
            {
                if (_player.mobaEvent._team == _player._side)
                {
                    if (_player.mobaEvent._membersAttack.Count <= 1)
                        return;

                    for (int i = 0; i < _player.mobaEvent._membersAttack.Count; i++)
                    {
                        if (index == (int)_player.mobaEvent._membersAttack[i])
                        {
                            index = i;
                            break;
                        }
                    }

                    index++;
                    if (index >= _player.mobaEvent._membersAttack.Count) index = 0;
                    index = (int)_player.mobaEvent._membersAttack[index];
                }
                else
                {
                    if (_player.mobaEvent._membersDefence.Count <= 1)
                        return;

                    for (int i = 0; i < _player.mobaEvent._membersDefence.Count; i++)
                    {
                        if (index == (int)_player.mobaEvent._membersDefence[i])
                        {
                            index = i;
                            break;
                        }
                    }

                    index++;
                    if (index >= _player.mobaEvent._membersDefence.Count) index = 0;
                    index = (int)_player.mobaEvent._membersDefence[index];
                }
            }
            else
            {
                index++;
                if (index >= 5) index = 0;
            }

            _player = _player.Team._players[index];
        }
        else
        {
            List<EMMobaWarChessRole> roles = new List<EMMobaWarChessRole>();
            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if (role._player._side == _player._side)
                    roles.Add(role);
            }

            if (roles.Count <= 1)
                return;
            else
            {
                int index = 0;
                for (int i = 0; i < roles.Count; i++)
                {
                    if (roles[i]._player._playerPosition == _player._playerPosition)
                    {
                        index = i;
                        break;
                    }
                }
                index++;
                if (index >= roles.Count)
                    index = 0;

                _player = roles[index]._player;
            }
        }

        Show(_player._mobaPlayerChampionNew._champion.ID);
    }

    public void OnBackClick()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerChampion, this._canvasType);

        if (null == _player)
            return;

        if (UIManager.Instance.UIExists(UIModelName.WarChessOverview) && UIManager.Instance.GetUI(UIModelName.WarChessOverview).gameObject.activeSelf)
        {
            UIManager.Instance.GetUI(UIModelName.WarChessOverview).Reopen();
        }
        else
        {
            EMMobaWarChessManager.Instance.UIPause = false;
        }
    }

    public void OnTeamChangeClick()
    {
        if (null == _player)
            return;

        if (MobaGame.Exists)
        {
            int index = 0;
            if (null != _player.mobaEvent && _player.mobaEvent._state != MobaEvent.State.Ready)
            {
                if (_player.mobaEvent._team == _player._side)
                {
                    index = (int)_player.mobaEvent._membersDefence[0];
                }
                else
                {
                    index = (int)_player.mobaEvent._membersAttack[0];
                }
            }
            else
            {
                index = (int)_player._playerPosition;
            }
            _player = _player._game._teams[_player._sideD]._players[index];
        }
        else
        {
            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if (role._player._side != _player._side)
                {
                    _player = role._player;
                    break;
                }
            }
        }

        Show(_player._mobaPlayerChampionNew._champion.ID);
    }

    public void OnChangeToTeamMemberClick()
    {
        if (null == _player)
            return;

        int teamIndex = _player._side;
        List<int> ids = new List<int>();
        List<int> idsOppent = new List<int>();
        MobaEvent mobaEvent = EMMobaWarChessManager.Exists ? EMMobaWarChessManager.Instance.MobaEvent : null;
        if (null != mobaEvent && mobaEvent._state == MobaEvent.State.Ready)
        {
            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if (role._player._side == teamIndex)
                    ids.Add(role._player._teamMember._data.id);
                else
                    idsOppent.Add(role._player._teamMember._data.id);
            }

            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerChampion, _canvasType);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, _canvasType, _player._teamMember._data.id, ids, idsOppent, true, null);
        }
        else
        {
            for(int i =0;i< _player._game._teams[_player._side]._players.Length;i++)
            {
                ids.Add(_player._game._teams[_player._side]._players[i]._teamMember._data.id);
            }
            for (int i = 0; i < _player._game._teams[_player._sideD]._players.Length; i++)
            {
                idsOppent.Add(_player._game._teams[_player._sideD]._players[i]._teamMember._data.id);
            }
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerChampion, _canvasType);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, _canvasType, _player._teamMember._data.id, ids, idsOppent, true, null);
        }
    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnBackClick();
            return;
        }

        if (null == _player && !EMMobaWarChessManager.Exists)
            return;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            OnLeftMemberClick();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            OnRightMemberClick();
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            OnTeamChangeClick();
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnBackClick();
        }
        else if (Input.GetKeyDown(KeyCode.T))
        {
            OnChangeToTeamMemberClick();
        }
    }
}
