using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerChampionBattleInfo : MonoBehaviour
{
    public Text _level;
    public Text _hp;
    public Text _hpMax;
    public Text _ap;
    public Text _ad;
    public Text _def;
    public Text _res;
    public Text _move;
    public Text _adp;
    public Text _app;
    public List<UICareerChampionBattleBuff> _buffs;
    public RectTransform _buffContent;

    public void Show(EMMobaWarChessRole role)
    {
        _level.text = role._player.GetLevel().ToString();

        int maxHP = Mathf.FloorToInt(role._player.GetBaseHP());
        int baseHP = Mathf.FloorToInt(role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.HP, true));
        _hp.text = Mathf.FloorToInt(role._player.CurrentHp).ToString() + "/" + maxHP.ToString();
        if(maxHP - baseHP > 0)
            _hpMax.text = maxHP.ToString() + " <color=#E8B418>(" + baseHP + "+" + (maxHP - baseHP) + ")</color>";
        else if(maxHP - baseHP == 0)
            _hpMax.text = maxHP.ToString() + " <color=#E8B418>(" + baseHP + "</color>+0<color=#E8B418>)</color>";
        else
            _hpMax.text = maxHP.ToString() + " <color=#E8B418>(" + baseHP + "</color><color=#E13134>-" + (baseHP - maxHP) + "</color><color=#E8B418>)</color>";

        int ap = (int)role.GetChampionAbility(EMMobaChampionAbility.AP);
        int apBase = (int)role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AP, true);
        if(ap > apBase)
            _ap.text = ap.ToString() + " <color=#E8B418>(" + apBase + "+" + (ap - apBase) + ")</color>";
        else if(ap == apBase)
            _ap.text = ap.ToString() + " <color=#E8B418>(" + apBase + "</color>+0<color=#E8B418>)</color>";
        else
            _ap.text = ap.ToString() + " <color=#E8B418>(" + apBase + "</color><color=#E13134>-" + (apBase - ap) + "</color><color=#E8B418>)</color>";

        int ad = (int)role.GetChampionAbility(EMMobaChampionAbility.AD);
        int adBase = (int)role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AD, true);
        if(ad > adBase)
            _ad.text = ad.ToString() + " <color=#E8B418>(" + adBase + "+" + (ad - adBase) + ")</color>";
        else if (ad == adBase)
            _ad.text = ad.ToString() + " <color=#E8B418>(" + adBase + "</color>+0<color=#E8B418>)</color>";
        else
            _ad.text = ad.ToString() + " <color=#E8B418>(" + adBase + "</color><color=#E13134>-" + (adBase - ad) + "</color><color=#E8B418>)</color>";

        int def = (int)role.GetChampionAbility(EMMobaChampionAbility.DEF);
        int defBase = (int)role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.DEF, true);
        if(def > defBase)
            _def.text = def.ToString() + " <color=#E8B418>(" + defBase + "+" + (def - defBase) + ")</color>";
        else if (def == defBase)
            _def.text = def.ToString() + " <color=#E8B418>(" + defBase + "</color>+0<color=#E8B418>)</color>";
        else
            _def.text = def.ToString() + " <color=#E8B418>(" + defBase + "</color><color=#E13134>-" + (defBase - def) + "</color><color=#E8B418>)</color>";

        int res = (int)role.GetChampionAbility(EMMobaChampionAbility.RES);
        int resBase = (int)role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.RES, true);
        if(res > resBase)
            _res.text = res.ToString() + " <color=#E8B418>(" + resBase + "+" + (res - resBase) + ")</color>";
        else if (res == resBase)
            _res.text = res.ToString() + " <color=#E8B418>(" + resBase + "</color>+0<color=#E8B418>)</color>";
        else
            _res.text = res.ToString() + " <color=#E8B418>(" + resBase + "</color><color=#E13134>-" + (resBase - res) + "</color><color=#E8B418>)</color>";

        float move = role.GetChampionAbility(EMMobaChampionAbility.MoveRange);
        float moveBase = role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.MoveRange, true);
        if (move > moveBase)
            _move.text = move.ToString() + " <color=#E8B418>(" + moveBase + "+" + (move - moveBase) + ")</color>";
        else if (move == moveBase)
            _move.text = move.ToString() + " <color=#E8B418>(" + moveBase + "</color>+0<color=#E8B418>)</color>";
        else
            _move.text = move.ToString() + " <color=#E8B418>(" + moveBase + "</color><color=#E13134>-" + (moveBase - move) + "</color><color=#E8B418>)</color>";

        float adp = role.GetChampionAbility(EMMobaChampionAbility.ADP) * 100;
        float adpBase = role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.ADP, true) * 100;
        if(adp > adpBase)
            _adp.text = adp.ToString() + "% <color=#E8B418>(" + adpBase + "+" + (adp - adpBase) + "%)</color>";
        else if (adp == adpBase)
            _adp.text = adp.ToString() + "% <color=#E8B418>(" + adpBase + "</color>+0%<color=#E8B418>)</color>";
        else
            _adp.text = adp.ToString() + "% <color=#E8B418>(" + adpBase + "</color><color=#E13134>-" + (adpBase - adp) + "%</color><color=#E8B418>)</color>";

        float app = role.GetChampionAbility(EMMobaChampionAbility.APP) * 100;
        float appBase = role._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.APP, true) * 100;
        if(app > appBase)
            _app.text = app.ToString() + "% <color=#E8B418>(" + appBase + "+" + (app - appBase) + "%)</color>";
        else if (app == appBase)
            _app.text = app.ToString() + "% <color=#E8B418>(" + appBase + "</color>+0%<color=#E8B418>)</color>";
        else
            _app.text = app.ToString() + "% <color=#E8B418>(" + appBase + "</color><color=#E13134>-" + (appBase - app) + "%</color><color=#E8B418>)</color>";

        #region Show Buff

        HideAllBuff();

        //Temp buff
        foreach (var buff in role._buffs)
        {
            GetBuff().Show(buff, buff._source);
        }

        //Fixed buff
        ///Key Level
        foreach (var item in role._player._mobaPlayerChampionNew._champion._keyLevel)
        {
            if (item._key <= role._player._mobaPlayerChampionNew.Level)
            {
                GetBuff().Show(item._buff._effect, role._player, role._player);
            }
        }
        ///Key Eco
        foreach (var item in role._player._mobaPlayerChampionNew._champion._keyECO)
        {
            if (item._key <= role._player.GoldHave)
            {
                GetBuff().Show(item._buff._effect, role._player, role._player);
            }
        }

        ///effect
        if(null != role._player._mobaPlayerChampionNew._skillEffect && null != role._player._mobaPlayerChampionNew._skillEffect._effect &&
            role._player._mobaPlayerChampionNew._skillEffect._effect._type == CfgCareerTalentSkillEffect.EffectType.Sim && role._player._mobaPlayerChampionNew._skillEffect._enbaled)
        {
            foreach(var effect in role._player._mobaPlayerChampionNew._skillEffect._effect._effects)
                GetBuff().Show(effect, role._player, role._player);
        }

        #endregion

        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    void HideAllBuff()
    {
        foreach (var item in _buffs)
        {
            Utility.SetActive(item.gameObject, false);
        }
    }

    UICareerChampionBattleBuff GetBuff()
    {
        foreach (var item in _buffs)
        {
            if (!item.gameObject.activeSelf)
            {
                return item;
            }
        }

        UICareerChampionBattleBuff buff = Instantiate(_buffs[0]);
        Utility.SetParent(buff.transform, _buffs[0].transform.parent);
        _buffs.Add(buff);

        return buff;
    }
}
