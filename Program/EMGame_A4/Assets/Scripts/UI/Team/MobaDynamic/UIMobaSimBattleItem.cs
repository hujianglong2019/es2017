using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;
using XL.Game.Language;

public class UIMobaSimBattleItem : MonoBehaviour
{
    public UIMobaSimBattleHero _hero;
    public RectTransform _hp, _hpShine;
    public Animator _hpShineAnim;
    public List<UIMobaSimBattleBuff> _buffs;
    public List<GameObject> _effects;

    public GameObject _deadEffect;

    public GameObject _result;
    public Text _exp, _gold;

    public Animator _heroAnim;

    protected Action<UIMobaSimBattleBuff> _onBuffEnter;
    protected Action _onBuffExit;

    public MobaCorePlayer _player
    {
        private set;
        get;
    }

    void Update()
    {
        if(_hpShine.localScale.x > _hp.localScale.x)
        {
            _hpShine.localScale -= new Vector3(Time.deltaTime * 0.5f, 0, 0);
        }

        if (_hpShine.localScale.x < _hp.localScale.x)
        {
            _hpShine.localScale = _hp.localScale;
        }
    }

    public void ShowResult(int exp, int gold)
    {
        if(null != _result)
        {
            _result.SetActive(true);
            _exp.text = exp.ToString();
            _gold.text = gold.ToString();
        }
    }

    public void ShowHP(bool playShine = true)
    {
        _hp.localScale = new Vector3(_player._currentHp / _player._hp, 1, 1);

        if(playShine)
            _hpShineAnim.Play("Shine");

        if (_player.IsDead())
        {
            Utility.SetActive(_deadEffect, true);
        }
        else
        {
            Utility.SetActive(_deadEffect, false);
        }
    }

    public void ShowBuff(List<MobaCorePlayer> self, List<MobaCorePlayer> op)
    {
        foreach (var item in _buffs)
        {
            Utility.SetActive(item.gameObject, false);
        }

        string skillRestraintContent = "", playerAttributeContent = "", championCharacterContent = "";

        //英雄技巧
        foreach (var player in op)
        {
            //熟练度被压制
            if (_player.GetChampionSkillLevelBuff(player) != 0)
            {
                skillRestraintContent += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.SKILL_LEVEL_BERESTRAINT_CONTENT"), Language.Instance.GetText(player._mobaPlayerChampion._champion.name) +" " + Language.Instance.GetText("STRINGS.UI.MOBA_BP.HEROLEVEL" + player._mobaPlayerChampion._skillStarLevel), Mathf.Abs(_player.GetChampionSkillLevelBuff(player)).ToString("0%")) + "\n";
            }
            //被对手克制
            if (_player.GetChampionSkillRestraintBuff(player) != 0)
            {
                LuaManager.CfgMobaSkillRestrain beRestrain = _player._mobaPlayerChampion.BeRestrain(player);
                if (beRestrain != null)
                {
                    skillRestraintContent += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.SKILL_BERESTRAINT_CONTENT"), Language.Instance.GetText(player._mobaPlayerChampion._champion.name) + " " + Language.Instance.GetText(player._mobaPlayerChampion.Skill.name), Mathf.Abs(_player.GetChampionSkillRestraintBuff(player)).ToString("0%")) + "\n";
                }
            }
        }
        if(!string.IsNullOrEmpty(skillRestraintContent))
        {
            GetBuffItem().Show(_player, "skill_berestraint", skillRestraintContent, _onBuffEnter, _onBuffExit);
        }

        //选手属性
        if(_player.mobaEvent._type == MobaEventController.EventType.Kill)
        {
            playerAttributeContent += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.PLAYERATTRIBUTE_SOLO_CONTENT"), (_player.GetPlayerAttribute(EMGameAblilityMoba.solo) + _player.GetTeammateAttributeBuff(self)[EMGameAblilityMoba.solo]).ToString("0"), (_player.GetPlayerAttributeBuff(self, op, MobaEventController.EventType.Kill)).ToString("0%"));
            GetBuffItem().Show(_player, "playerAttribute_solo", playerAttributeContent, _onBuffEnter, _onBuffExit);
        }
        else if(_player.mobaEvent._type == MobaEventController.EventType.Combat)
        {
            playerAttributeContent += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.PLAYERATTRIBUTE_TEAMFIGHT_CONTENT"), (_player.GetPlayerAttribute(EMGameAblilityMoba.teamfight) + _player.GetTeammateAttributeBuff(self)[EMGameAblilityMoba.teamfight]).ToString("0"), (_player.GetPlayerAttributeBuff(self, op, MobaEventController.EventType.Combat)).ToString("0%"));
            GetBuffItem().Show(_player, "playerAttribute_teamfight", playerAttributeContent, _onBuffEnter, _onBuffExit);
        }            

        //英雄角色 
        for(int i = 0; i < _player._mobaPlayerChampion._champion.role.Length; i ++)
        {
            championCharacterContent = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_CHARACTER_CONTENT"), Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + _player._mobaPlayerChampion._champion.role[i]) , _player._mobaPlayerChampion._champion.roleAbility[i].ToString()) + "\n";
            foreach (var buff in _player._mobaPlayerChampion.buffs[i])
            {
                championCharacterContent += buff.GetBuffDescription() + "\n";
            }
            championCharacterContent += "\n";
            GetBuffItem().Show(_player, "champion_character_" + _player._mobaPlayerChampion._champion.role[i], championCharacterContent, _onBuffEnter, _onBuffExit);
        }

        //经济加成
        string ecoContent = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.ECONOMIC_CONTENT"), _player._mobaPlayerChampion.GetGoldHaveEffectATK().ToString(), _player._mobaPlayerChampion.GetGoldHaveEffectHP().ToString()); 
        GetBuffItem().Show(_player, "economic", ecoContent, _onBuffEnter, _onBuffExit);

        //装备需求
        string equipContent = "";
        float ecoBuff = _player.GetEconomicBuff();
        if (ecoBuff > 0)
        {
            equipContent = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.EQUIP_REQUIRE_ADD_CONTENT"), (ecoBuff).ToString("0%"));
        }
        else if(ecoBuff < 0)
        {
            equipContent = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.EQUIP_REQUIRE_REDUCE_CONTENT"), (Math.Abs(ecoBuff)).ToString("0%"));
        }
        if(!string.IsNullOrEmpty(equipContent))
        {
            GetBuffItem().Show(_player, "equip_require", equipContent, _onBuffEnter, _onBuffExit);
        }

        //强势期
        if(_player.GetChampionStrongPeriodBuff() > 0)
        {
            string strongPeriodContent = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.STRONGPERIOD_TITLE");
            foreach (var item in _player._mobaPlayerChampion._champion.strongTerm)
            {
                strongPeriodContent += Language.Instance.GetText(LuaManager.Instance._contentTextData[item].name) + " ";
            }
            strongPeriodContent += "\n";
            strongPeriodContent += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.STRONGPERIOD_CONTENT"), (_player.GetChampionStrongPeriodBuff()).ToString("0%"));
            GetBuffItem().Show(_player, "strongPeriod", strongPeriodContent, _onBuffEnter, _onBuffExit);
        }

        //队友加成
        string teammateContent = "";
        int teammateBuffCount = 0;
        //TODO 暂时只有ADC享受SUP加成
        if(_player._playerPosition == MobaPlayerPosition.adc && self.Find((n)=>(n._playerPosition == MobaPlayerPosition.support)) != null)
        {
            teammateContent = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.TEAMMATE_BUFF_ADC") + "\n";
            foreach (var item in _player.GetTeammateAttributeBuff(self))
            {
                if (item.Value != 0)
                {
                    teammateBuffCount++;
                    teammateContent += Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + item.Key.ToString().ToUpper()) + " +" + item.Value.ToString("0") + "\n";
                }
            }
        }
        else if(_player._playerPosition == MobaPlayerPosition.support && self.Find((n) => (n._playerPosition == MobaPlayerPosition.adc)) != null)
        {
            teammateContent = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.TEAMMATE_BUFF_SUPPORT") + "\n";
            foreach (var item in _player.GetTeammateAttributeBuff(self))
            {
                if (item.Value != 0)
                {
                    teammateBuffCount++;
                    teammateContent += Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + item.Key.ToString().ToUpper()) + " " + item.Value.ToString("0") + "\n";
                }
            }
        }
        if(teammateBuffCount > 0 && !string.IsNullOrEmpty(teammateContent))
        {
            GetBuffItem().Show(_player, "teammate_buff", teammateContent, _onBuffEnter, _onBuffExit);
        }

        //其他
        //英雄搭配
        string championCooperateContent = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_COLLOCATION_COOPERATION");
        float teammateBuff = 0;
        foreach (MobaCorePlayer player in self)
        {
            if (_player._mobaPlayerChampion._championRelationShipCooperates.ContainsKey(player._mobaPlayerChampion._champion.id))
            {
                championCooperateContent += Language.Instance.GetText(player._mobaPlayerChampion._champion.name) + " ";
                teammateBuff += _player._mobaPlayerChampion._championRelationShipCooperates[player._mobaPlayerChampion._champion.id]._championBuff.atkBuff;
            }
        }
        if (teammateBuff > 0)
        {
            championCooperateContent += "\n";
            championCooperateContent += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_ADDDAMAGE"), (teammateBuff).ToString("0%"));
        }
        else
            championCooperateContent = "";

        string championRestraintContent = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_COLLOCATION_RESTRAINT");
        float enemyBuff = 0;
        foreach (MobaCorePlayer player in op)
        {
            if (_player._mobaPlayerChampion._championRelationShipCounters.ContainsKey(player._mobaPlayerChampion._champion.id))
            {
                championRestraintContent += Language.Instance.GetText(player._mobaPlayerChampion._champion.name) + " ";
                enemyBuff += _player._mobaPlayerChampion._championRelationShipCounters[player._mobaPlayerChampion._champion.id]._championBuff.atkBuff;
            }
        }
        if (enemyBuff > 0)
        {
            championRestraintContent += "\n";
            championRestraintContent += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_ADDDAMAGE"), (enemyBuff).ToString("0%"));
        }
        else
            championRestraintContent = "";

        if (!string.IsNullOrEmpty(championCooperateContent) || !string.IsNullOrEmpty(championRestraintContent))
        {
            GetBuffItem().Show(_player, "other", championCooperateContent + championRestraintContent, _onBuffEnter, _onBuffExit);
        }
    }

    public void Show(MobaCorePlayer player, List<MobaCorePlayer> self, List<MobaCorePlayer> op, Action<UIMobaSimBattleHero> onHeroEnter, Action onHeroExit, Action<UIMobaSimBattleBuff> onBuffEnter, Action onBuffExit)
    {
        _player = player;

        ShowHP(false);
        _hpShine.localScale = _hp.localScale;

        _hero.Show(player, onHeroEnter, onHeroExit);

        _onBuffEnter = onBuffEnter;
        _onBuffExit = onBuffExit;

        //显示buff
        ShowBuff(self, op);

        if (null != _result)
            _result.SetActive(false);

        foreach (var effect in _effects)
        {
            Utility.SetActive(effect, false);
        }
    }

    public enum Effect
    {
        Normal,
        BeRestraint,
        Restraint,
    }

    public float PlayAnim(string name)
    {
        float time = 0;

        _heroAnim.Play(name);

        switch(name)
        {
            case "attack":
                time = 0.42f;
                break;
            case "hit":
                time = 0.25f;
                break;
        }
        //foreach (var item in _heroAnim.runtimeAnimatorController.animationClips)
        //{
        //    if(item.name == name)
        //    {
        //        time = item.averageDuration;
        //    }
        //} 

        return time;
    }

    public void PlayEffect(Effect effect)
    {
        foreach (var e in _effects)
        {
            if(e.name == effect.ToString())
            {
                e.SetActive(true);
                break;
            }
        }
    }

    UIMobaSimBattleBuff GetBuffItem()
    {
        for (int i = 0; i < _buffs.Count; i++)
        {
            if (!_buffs[i].gameObject.activeSelf)
            {
                return _buffs[i];
            }
        }

        UIMobaSimBattleBuff newItem = Instantiate(_buffs[0]);
        RectTransform template = _buffs[0].GetComponent<RectTransform>();
        newItem.transform.SetParent(template.parent);
        newItem.transform.localScale = Vector3.one;
        newItem.transform.localPosition = Vector3.zero;
        newItem.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + (_player._side == 0 ? -1 : 1) * (_buffs.Count % 6) * (template.sizeDelta.x + 5), template.anchoredPosition.y + (_buffs.Count / 6 + (_buffs.Count % 6 == 0 ? -1 : 0) * (template.sizeDelta.y + 5)));

        _buffs.Add(newItem);

        return newItem;
    }
}
