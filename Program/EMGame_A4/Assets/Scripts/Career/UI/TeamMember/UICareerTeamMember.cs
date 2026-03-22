using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using DG.Tweening;
using System;

public class UICareerTeamMember : UICareerBase
{
    public Text _nickName;
    public Text _name;
    public Text _clubName;
    public Image _role, _roleBg;
    public Text _desc;
    public Text _position;
    public Text _level;
    public Text _exp;
    public UIPolygon _ability;
    public Text[] _abilityTitle;
    public Text _spiritLimitTitle, _stressLimitTitle;
    public Text _spiritLimit, _spiritCurrent, _stressLimit, _stressCurrent;
    public UIScrollViewLayoutGroup _heroPool, _talentPool;

    public GameObject _heroPanel, _talentPanel;
    public GameObject _btnChangeMember, _btnChangeToTalent, _btnChangeToHero;
    public GameObject _btnBack, _btnChangeTeam, _btnChangeToHeroDetail;

    protected EMCareerRole _careerRole;
    protected List<HeroAndSkillItem> _heroes;

    protected bool _inBattle;
    protected Action _callback;


    int ID;
    List<int> _membersID;
    List<int> _membersIDOpponent;
    List<int> _membersCurrent;
    int _currentID;


    /// <summary>
    /// argument int memberID,list<int> membersID,list<int> oppMembersID,bool inBattle,Action callback
    /// </summary>
    /// <param name="argument"></param>
    public override void Open(params object[] argument)
    {
        if (argument.Length < 5)
            Debug.LogError("UICareerTeamMember argument error! ");

        ID = 0;
        if (argument[0]!=null)
            ID = int.Parse(argument[0].ToString());

        _membersID = null;
        _membersCurrent = null;
        if (argument[1] != null)
        {
            _membersID = argument[1] as List<int>;
            _membersCurrent = _membersID;
        }

        _membersIDOpponent = null;
        if (argument[2] != null)
            _membersIDOpponent = argument[2] as List<int>;

        if (argument[3] != null)
            _inBattle = (bool)argument[3];

        if (argument[4] != null)
            _callback = argument[4] as Action;

        base.Open(argument);

        Show(ID);
        OnHeroClick();

        if (_inBattle && EMMobaWarChessManager.Exists && EMMobaWarChessManager.Instance.gameObject.activeSelf)
        {
            EMMobaWarChessManager.Instance._render.ShowBlurEffect(true);
        }

        else if (_canvasType == UIManager.CanvasType.moba_top)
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

        foreach (var item in _heroPool.GetComponentsInChildren<UICareerSkillHint>())
        {
            item._canvas = _canvasType;
        }
        foreach (var item in _talentPool.GetComponentsInChildren<UICareerSkillHint>())
        {
            item._canvas = _canvasType;
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        Show(_currentID);

        this.GetComponent<CanvasGroup>().alpha = 1F;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if(_inBattle && EMMobaWarChessManager.Exists && EMMobaWarChessManager.Instance.gameObject.activeSelf)
        {
            EMMobaWarChessManager.Instance._render.ShowBlurEffect(false);
            //MobaUIController.Instance.gameObject.SetActive(true);
        }

        if (_canvasType == UIManager.CanvasType.moba_top)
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

        if (_callback != null)
            _callback();
    }

    public override void Hide()
    {
        this.GetComponent<CanvasGroup>().alpha = 0F;
    }

    protected override void ShowBottomBar()
    {
        Utility.SetActive(_btnChangeMember, _membersID != null && _membersID.Count>1);
        Utility.SetActive(_btnChangeTeam, _membersIDOpponent != null);
        Utility.SetActive(_btnChangeToHeroDetail, _inBattle);
    }

    protected override void HideBottomBar()
    {

    }

    protected override void ShowExtroBottomButtons()
    {
        base.ShowExtroBottomButtons();
    }

    void OnEnable()
    {
        StartCoroutine(PolygonCO());
        this.GetComponent<CanvasGroup>().alpha = 0;
    }

    void OnDisable()
    {
        StopCoroutine(PolygonCO());
    }

    IEnumerator PolygonCO()
    {
        yield return null;
        _ability.Refresh();
        yield break;
    }

    void Show(int npcID)
    {
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
        _currentID = npcID;

        _careerRole = null;
        if (npcID == 0) //玩家
        {
            _careerRole = GameManager.Instance._careerGame._player;
        }
        else if(npcID < 0)
        {
            _careerRole = new EMCareerOpponent();
            _careerRole.Init(GameManager.Instance._careerGame._roleManager.GetRole((uint)(-npcID)));
        }
        else
        {
            _careerRole = GameManager.Instance._careerGame.GetNPC((uint)npcID);
        }

        if(null != _careerRole)
        {
            if (_inBattle && !MobaGame.Exists && npcID != 0)
            {
                _nickName.text = "???";
                _name.text = "?";
                _clubName.ShowText("?");
                _level.text = "?";
                _exp.text = "?";

                if (EMMobaWarChessManager.Exists)
                {
                    foreach (var role in EMMobaWarChessManager.Instance._roles)
                    {
                        if(role._player._teamMember._data.id == npcID)
                        {
                            _level.text = role._player._roleLevel.ToString();
                            break;
                        }
                    }
                }
            }
            else
            {
                _nickName.text = _careerRole._nickName;
                _name.text = _careerRole._name;

                if (npcID >= 0)
                {
                    _clubName.ShowText(GameManager.Instance._careerGame._player._teamName);
                }
                else
                {
                    //if (null != GameManager.Instance.GetCurrentMatch())
                    //    _clubName.ShowText(GameManager.Instance.GetCurrentMatch().Club2._data.name);
                    bool shown = false;
                    foreach (var team in GameManager.Instance._careerGame._teamManager._values)
                    {
                        foreach(var member in team._members)
                        {
                            if((int)member.ID == Mathf.Abs(npcID))
                            {
                                _clubName.ShowText(team._name);
                                shown = true;
                                break;
                            }
                        }

                        if (shown)
                            break;
                    }

                    if (!shown)
                        _clubName.ShowText("");
                }
                _level.text = _careerRole._level.ToString();
                _exp.text = (Mathf.CeilToInt(_careerRole.LEVELUP_EXP - _careerRole.GameExp)).ToString() + "EXP";
            }

            _role.sprite = _roleBg.sprite = _careerRole.GetRoleHalfImage();
            _desc.text = XL.Game.Language.Language.Instance.GetText(_careerRole.GetRoleDesc());
            _position.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + _careerRole._position.ToString().ToUpper());

            for (int i = 0; i < 5; i++)
            {
                _ability.VerticesDistances[i] = Mathf.Sqrt( _careerRole._gamerAbility[i]) / 10;
                _abilityTitle[i].text = LanguageManager.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + ((EMGameAblilityMoba)(i + 1)).ToString().ToUpper()) + "(" + (((int)_careerRole._gamerAbility[i])).ToString() + ")";
            }
            _ability.Refresh();

            _spiritLimit.text = _careerRole._spiritCurrent.ToString() + "/";
            _spiritCurrent.text = _careerRole._spiritLimit.ToString();
            _stressLimit.text = _careerRole._stressCurrent.ToString() + "/";
            _stressCurrent.text = _careerRole._stressLimit.ToString();
            _spiritLimitTitle.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.SPIRITUPPERLIMIT");
            _stressLimitTitle.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.STRESSUPPERLIMIT");

            _heroes = new List<HeroAndSkillItem>();
            foreach (var hero in GameManager.Instance._careerGame._championManager._Champions)
            {
                List<EMTeamMember.MemberSkill> skills = _careerRole.GetHeroSkill((int)hero.ID);
                if (skills.Count > 0)
                {
                    skills.Sort((x, y) => (y.star.CompareTo(x.star)));
                    _heroes.Add(new HeroAndSkillItem() { _hero = hero.ID, _skill = skills[0] });
                }
            }

            _heroes.Sort((x, y) => (y._skill.star.CompareTo(x._skill.star)));

            _heroPool.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnHeroPoolItemUpdate), _heroes.Count);

            _talentPool.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTalentPoolItemUpdate), _careerRole._talents.Count);
        }
    }

    bool OnHeroPoolItemUpdate(int index, GameObject item)
    {
        if (index >= _heroes.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerHeroAndSkillItem>().Show(_heroes[index], _careerRole);
        return true;
    }

    bool OnTalentPoolItemUpdate(int index, GameObject item)
    {
        if (null == _careerRole || index >= _careerRole._talents.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerSkillItem>().Show(_careerRole._talents[index]);
        return true;
    }

    public void OnLeftMemberClick()
    {
        if (null == _membersCurrent)
            return;

        if (null == _careerRole)
            return;

        int index = 0;
        for (int i = 0; i < _membersCurrent.Count; i++)
        {
            if (_membersCurrent[i] == _currentID)
            {
                index = i;
                break;
            }
        }

        if (index > 0)
        {
            Show(_membersCurrent[index - 1]);
        }
        else
        {
            Show(_membersCurrent[_membersCurrent.Count - 1]);
        }
    }

    public void OnRightMemberClick()
    {
        if (null == _membersCurrent)
            return;

        if (null == _careerRole)
            return;

        int index = 0;
        for (int i = 0; i < _membersCurrent.Count; i++)
        {
            if (_membersCurrent[i] == _currentID)
            {
                index = i;
                break;
            }
        }

        if (index < _membersCurrent.Count - 1)
        {
            Show(_membersCurrent[index + 1]);
        }
        else
        {
            Show(_membersCurrent[0]);
        }
    }

    public void OnTalentClick()
    {
        _talentPanel.SetActive(true);
        _btnChangeToTalent.SetActive(false);
        _heroPanel.SetActive(false);
        _btnChangeToHero.SetActive(true);
    }

    public void OnHeroClick()
    {
        _talentPanel.SetActive(false);
        _btnChangeToTalent.SetActive(true);
        _heroPanel.SetActive(true);
        _btnChangeToHero.SetActive(false);
    }

    public void OnBackClick()
    {
        if (_inBattle)
        {
            if (UIManager.Instance.UIExists(UIModelName.WarChessOverview) && UIManager.Instance.GetUI(UIModelName.WarChessOverview).gameObject.activeSelf)
            {
                UIManager.Instance.GetUI(UIModelName.WarChessOverview).Reopen();
            }
            else
            {
                EMMobaWarChessManager.Instance.UIPause = false;
            }
        }
         
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }

    public void OnTeamChangeClick()
    {
        if (_membersIDOpponent==null)
            return;
        if (_membersCurrent == _membersIDOpponent)
            _membersCurrent = _membersID;
        else _membersCurrent = _membersIDOpponent;

        Utility.SetActive(_btnChangeMember, _membersCurrent != null && _membersCurrent.Count > 1);

        Show(_membersCurrent[0]);
    }

    public void OnChangeToHeroClick()
    {
        if (!_inBattle)
            return;

        if (MobaGame.Exists)
        {
            int index = 0;
            EMTeam team = _careerRole is EMCareerOpponent ? GameManager.Instance.GetCurrentMatch().Team2 : GameManager.Instance.GetCurrentMatch().Team1;
            int id = (_careerRole is EMCareerOpponent ? -1 : 1) * (int)_careerRole.GetGameID();
            for (int i = 0; i < 5; i++)
            {
                if (team._data.members[i] == id)
                {
                    index = i;
                    break;
                }
            }

            MobaCorePlayer player = MobaGame.Instance.GetCoreGame()._teams[id >= 0 ? 0 : 1]._players[index];

            UIManager.Instance.Command(UIOperation.Hide, this._modleName, _canvasType);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, _canvasType, player._mobaPlayerChampionNew._champion.ID, player);
        }
        else if(EMMobaWarChessManager.Exists)
        {
            MobaCorePlayer player = null;
            bool isSelf = false;
            int team = 0;
            foreach (var item in _membersID)
            {
                if (item == 0)
                {
                    isSelf = true;
                    break;
                }
            }

            if(isSelf)
            {
                if (_membersID == _membersCurrent)
                {
                    team = 0;
                }
                else
                    team = 1;
            }
            else
            {
                if (_membersID == _membersCurrent)
                {
                    team = 1;
                }
                else
                    team = 0;
            }

            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if(role._player._side == team && role._player._teamMember._data.id == _currentID)
                {
                    player = role._player;
                    break;
                }
            }

            if (null != player)
            {
                UIManager.Instance.Command(UIOperation.Hide, this._modleName, _canvasType);
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, _canvasType, player._mobaPlayerChampionNew._champion.ID, player);
            }
        }
    }

    public class HeroAndSkillItem
    {
        public uint _hero;
        public EMTeamMember.MemberSkill _skill;
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            OnLeftMemberClick();
            UIManager.Instance.HideCareerSkillWindow();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            OnRightMemberClick();
            UIManager.Instance.HideCareerSkillWindow();
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            if(_btnChangeToHero.gameObject.activeSelf)
            {
                OnHeroClick();
            }
            else if (_btnChangeToTalent.gameObject.activeSelf)
            {
                OnTalentClick();
            }
            UIManager.Instance.HideCareerSkillWindow();
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnBackClick();
        }
        else if (Input.GetKeyDown(KeyCode.T))
        {
            OnChangeToHeroClick();
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            OnTeamChangeClick();
            UIManager.Instance.HideCareerSkillWindow();
        }
        return true;
    }
}
