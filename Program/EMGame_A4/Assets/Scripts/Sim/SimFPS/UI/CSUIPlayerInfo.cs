using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

 
public class CSUIPlayerInfo : MonoBehaviour  {

    public Color[] _bleed_color;
    public Color[] _bg_color1;
    public Color[] _bg_color2;

    public Image _bg1;
    public Image _bg2;
    public Image _bg3, _bg4;
    public UITeamMemberHead _head;

    public Image _imgHp;
    public Text _hp;
    public Image _imgArmor;
   
    public Image _gunIcon;
    public Image _secondGunIcon;
    public Image _guardIcon;
    public RectTransform _gears;
    public List<Image> _gearIcon;//投掷物 + 拆弹器
    public RectTransform _deadEffect;
    public List<GameObject> _skills;

    public Text _money;
    public Text _roundSpendMoney;
    public Text _kill;
    public Text _assist;
    public Text _dead;

    public Image _selected;

    [HideInInspector]
    public int _team;
    [HideInInspector]
    public int _playerIndex;

    private CSPlayer _player;

    void Awake()
    {
        EventTriggerListener.Get(gameObject).onEnter = PlayerSeleted;
        EventTriggerListener.Get(gameObject).onExit = PlayerUnSeleted;
        Selected(false);
    }

    public void Init(int team, int player)
    {
        _team = team;
        _playerIndex = player;

        _player = CSGameManager.Instance._teams[_team]._players[_playerIndex];

        _head.Show(_player._teamMember);

        _player.SetUIEvent(HPChange, Reborn, WeaponChange, ItemChange, StatChange, ArmorChange, SkillChange);
    }

    void Reborn()
    {
        _imgHp.transform.localScale = Vector3.one;
        _imgHp.color = _bleed_color[(int) CSGameManager.Instance._teams[_team]._side];
        _imgArmor.transform.localScale = new Vector3(_player._playerGameStat.armor / CSGameCfg._baseArmor, 1, 1);

        _bg1.color = _bg_color1[(int) CSGameManager.Instance._teams[_team]._side];
        _bg2.color = _bg_color2[(int) CSGameManager.Instance._teams[_team]._side];
        _bg3.color = _bg_color1[(int) CSGameManager.Instance._teams[_team]._side];
        _bg4.color = _bg_color1[(int) CSGameManager.Instance._teams[_team]._side];

        //_hp.gameObject.SetActive(false);
        //_gunIcon.gameObject.SetActive(true);
        _gears.gameObject.SetActive(true);
        _deadEffect.gameObject.SetActive(false);
    }

    void ArmorChange()
    {
        _imgArmor.transform.localScale = new Vector3(_player._playerGameStat.armor / CSGameCfg._baseArmor, 1, 1);
    }

    void HPChange()
    {
        //_hp.text = _player._playerRoundStat.CurrentHp.ToString();
        _imgHp.transform.localScale = new Vector3(_player._playerRoundStat.CurrentHp / CSGameCfg._baseHp, 1, 1);

        _imgArmor.transform.localScale = new Vector3(_player._playerGameStat.armor / CSGameCfg._baseArmor, 1, 1);

        if (_player._playerRoundStat.CurrentHp <= 0)
        {
            //_hp.gameObject.SetActive(false);
            _gunIcon.gameObject.SetActive(false);
            _gears.gameObject.SetActive(false);
            _deadEffect.gameObject.SetActive(true);
        }
    }

    void WeaponChange()
    {
        if (_player.PrimaryWeapon != EMWeapon.NONE)
        {
            _gunIcon.sprite = ResourceManager.FindSprite("UI/fps", _player.PrimaryWeapon.ToString());
            _gunIcon.SetNativeSize();
            _gunIcon.gameObject.SetActive(true);
        }
        else
        {
            _gunIcon.gameObject.SetActive(false);
        }

        if (_player.SecondaryWeapon != EMWeapon.NONE)
        {
            _secondGunIcon.sprite = ResourceManager.FindSprite("UI/fps", _player.SecondaryWeapon.ToString());
            _secondGunIcon.gameObject.SetActive(true);
        }
        else
        {
            _secondGunIcon.gameObject.SetActive(false);
        }
    }

    void ItemChange()
    {
        _guardIcon.gameObject.SetActive(false);
        foreach (var img in _gearIcon)
            img.gameObject.SetActive(false);

        foreach (var gear in _player._gearAndGrenade)
        {
            EMWeapon name = gear.Key;

            if (name == EMWeapon.KevlarVest || name == EMWeapon.KevlarVestHelmet)
            {
                _guardIcon.gameObject.SetActive(true);
                _guardIcon.sprite = ResourceManager.FindSprite("UI/fps", name.ToString());
            }
            else
            {
                if (gear.Value > 0)
                {
                    for(int n=0;n < gear.Value;n++)
                    {
                        for (int i = 0; i < _gearIcon.Count; i++)
                        {
                            if (_gearIcon[i].gameObject.activeSelf == false)
                            {
                                _gearIcon[i].gameObject.SetActive(true);
                                _gearIcon[i].sprite = ResourceManager.FindSprite("UI/fps", name.ToString());
                                break;
                            }
                        }
                    }
                }
            }
        }
    }

    void StatChange()
    {
        _money.text = "$" + _player._playerGameStat.money.ToString();
        _roundSpendMoney.text = "-$" + _player._playerGameStat.spendMoney.ToString();

        _kill.text = _player._playerGameStat.kill.ToString();
        _assist.text = _player._playerGameStat.assist.ToString();
        _dead.text = _player._playerGameStat.dead.ToString();
    }

    void SkillChange()
    {
        for(int i=0;i< _player._playerStyle.Length;i++)
        {
            if(i >=_skills.Count)
            {
                GameObject skillobj = GameObject.Instantiate(_skills[0]);
                skillobj.GetComponent<RectTransform>().SetParent(_skills[0].GetComponent<RectTransform>().parent);
                skillobj.GetComponent<RectTransform>().localScale = _skills[0].GetComponent<RectTransform>().localScale;
                _skills.Add(skillobj);
            }

            EMTeamMember.FpsSkill skill = _player._teamMember.GetFPSSkill(_player._playerStyle[i]._skillID);

            Utility.SetActive(_skills[i].gameObject,true);
            if(_player._playerStyle[i]._inCondition && _player._playerRoundStat.CurrentHp>0)
            {
                _skills[i].transform.GetChild(0).GetComponent<Image>().sprite = skill.GetIcon();
                Utility.SetActive(_skills[i].transform.GetChild(0).gameObject, true);
                _skills[i].transform.GetChild(1).GetComponent<Image>().sprite = skill.GetIcon();
                Utility.SetActive(_skills[i].transform.GetChild(1).gameObject, false);
            }
            else
            {
                _skills[i].transform.GetChild(0).GetComponent<Image>().sprite = skill.GetIcon();
                Utility.SetActive(_skills[i].transform.GetChild(0).gameObject, false);
                _skills[i].transform.GetChild(1).GetComponent<Image>().sprite = skill.GetIcon();
                Utility.SetActive(_skills[i].transform.GetChild(1).gameObject, true);
            }
        }

        for(int i = _player._playerStyle.Length;i< _skills.Count;i++)
        {
            Utility.SetActive(_skills[i].gameObject, false);
        }
    }

    public void PlayerUnSeleted(GameObject obj)
    {
        CSUIFpsSimMain.Instance.HideAbility();
    }

    public void PlayerSeleted(GameObject obj)
    {
        foreach(var t in CSGameManager.Instance._teams)
        {
            foreach (var p in t._players)
            {
                if(null!= p._playerRender)
                    p._playerRender.UISelected(false);
            }
        }

        foreach(var playinfo in CSUIFpsSimMain.Instance._playerInfoUIs)
        {
            playinfo.Selected(false);
        }

        if (null != CSGameManager.Instance._teams[_team]._players[_playerIndex]._playerRender)
            CSGameManager.Instance._teams[_team]._players[_playerIndex]._playerRender.UISelected(true);
        CSUIFpsSimMain.Instance._playerInfoUIs[_team, _playerIndex].Selected(true);
    }

    public void Selected(bool value)
    {
        _selected.gameObject.SetActive(value);
        //if(value)
        //{
        //    CSPlayer p = CSGameManager.Instance._teams[_team]._players[_playerIndex];
        //    CSUIFpsSimMain.Instance.ShowAblility2(p, transform.position.y);
        //}
    }


}
