using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EMMobaWarChessUIPlayerDetail : MonoBehaviour
{
    public RectTransform _rectTransform;

    public Image _head;
    public UIHeroPoolItem _hero;
    public RectTransform _hpBar, _spiritBar, _stressBar;
    public Image _positionBg;
    public Text _k, _d, _a, _eco, _spirite, _stress, _spiritLimit, _stressLimit, _position, _hp, _level;
    public RectTransform _abilityParent;
    public List<Text> _abName;
    public List<Text> _abValue;

    protected MobaCorePlayer _player;

    private void Awake()
    {
        _abName = new List<Text>();
        _abValue = new List<Text>();

        for(int i=0;i< _abilityParent.childCount;i++)
        {
            _abName.Add(_abilityParent.GetChild(i).GetComponent<Text>());
            _abValue.Add(_abilityParent.GetChild(i).GetChild(0).GetComponent<Text>());
        }
    }

    void OnDisable()
    {
        _player = null;
    }

    public void Refresh()
    {
        if (null != _player)
            Show(_player);
    }

    public void Show(MobaCorePlayer player)
    {
        _player = player;
        //Utility.SetActive(this.gameObject, true);

        if (MobaGame.Exists)
        {
            EMCareerRole role;
            CfgCareerRole cfgRole;

            if (player._teamMember._data.id < 0)
            {
                role = null;
                cfgRole = GameManager.Instance._careerGame._roleManager.GetRole((uint)(-player._teamMember._data.id));
            }
            else if (player._teamMember._data.id > 0)
            {
                role = GameManager.Instance._careerGame.GetNPC((uint)player._teamMember._data.id);
                cfgRole = GameManager.Instance._careerGame._npcManager.GetNpc((uint)player._teamMember._data.id)._roleData;
            }
            else
            {
                role = GameManager.Instance._careerGame._player;
                cfgRole = GameManager.Instance._careerGame._player.roleData;
            }

            if (_head != null)
            {
                _head.sprite = cfgRole._imageHead;
            }

            if (_hero != null)
                _hero.Show(new EMTeamMember.MemberSkillData((int)player._mobaPlayerChampionNew._champion.ID, player._mobaPlayerChampionNew._skillStarLevel));
        }
        else
        {
            if(null != player._teamMember._role)
            {
                _head.sprite = player._teamMember._role.GetRoleHeadImage();
                if (_hero != null)
                    _hero.Show(new EMTeamMember.MemberSkillData((int)player._mobaPlayerChampionNew._champion.ID, player._mobaPlayerChampionNew._skillStarLevel));
            }
        }

        if(null != _positionBg)
        {
            _positionBg.sprite = ResourceManager.FindSprite("UI/CareerUI", player._side == 0 ? "bg_6" : "bg_7");
        }
           
        if (_position!=null)
            _position.text = player._playerPositionStr;


        if(_spirite!=null)
        {
            _spirite.text = player._spirit.ToString("f0");
        }
        if(null != _spiritLimit)
        {
            _spiritLimit.text = player._spiritLimit.ToString("f0");
        }
        if(null != _spiritBar)
        {
            _spiritBar.localScale = new Vector3(player._spirit / player._spiritLimit, 1, 1);
        }

        if (_stress != null)
        {
            _stress.text = player._stress.ToString("f0");
        }
        if (null != _stressLimit)
        {
            _stressLimit.text = player._stressLimit.ToString("f0");
        }
        if (null != _stressBar)
        {
            _stressBar.localScale = new Vector3(player._stress / player._stressLimit, 1, 1);
        }

        if (_k != null)
            _k.text = player._playerStatistics.kill.ToString();

        if (_d != null)
            _d.text = player._playerStatistics.dead.ToString();

        if (_a != null)
            _a.text = player._playerStatistics.assist.ToString();

        if (_eco != null)
            _eco.text = player.GoldHave.ToString("f0");

        if(_hpBar!=null)
            _hpBar.sizeDelta = new Vector3(player.CurrentHp / player.MaxHp() * 311, _hpBar.sizeDelta.y);

        if(_hp!=null)
            _hp.text = Mathf.CeilToInt(player.CurrentHp) + "/" + ((int)player.MaxHp());

        if(_level!=null)
            _level.text = player._mobaPlayerChampionNew.Level.ToString();

        ShoWAbility(player);
    }

    void ShoWAbility(MobaCorePlayer player)
    {
        if (null == player || null == player.GetRole())
            return;

        for(int i=1;i<=6;i++)
        {
            EMMobaChampionAbility ab = (EMMobaChampionAbility)i;
            _abName[i - 1].text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + ab.ToString().ToUpper());
            _abValue[i - 1].text = player.GetRole().GetChampionAbility(ab).ToString("f0");
        }
    }
}
