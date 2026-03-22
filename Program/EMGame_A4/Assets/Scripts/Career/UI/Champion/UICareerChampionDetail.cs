using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using UnityEngine;
using UnityEngine.UI;

public class UICareerChampionDetail : MonoBehaviour
{
    public Text _name;
    public Image _icon;
    public Image _attackBg;
    public Text _defense, _offense, _move;
    public Image _majorIcon, _majorIcon1, _majorIcon2;
    public Text _majorName, _majorName1, _majorName2, _majorValue, _majorValue1, _majorValue2;
    public GameObject _majorSingle, _majorDouble;
    //public GameObject _levelGO;
    public Text _hp, _ad, _ap, _def, _res, _moveRange, _atkRange;
    public Text _StrongPeriod;

    public void Show(uint id)
    {
        CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion(id);
        Show(cfg);
    }

    public void Show(CfgChampionNew cfg)
    {
        if (null == cfg)
            return;

        if(null != _name)
            _name.text = Language.Instance.GetText(cfg._name);
        if(null != _icon)
            _icon.sprite = cfg._image;
        if (null != _defense)
        {
            if (cfg._tag == EMMobaChampionTag.AP)
            {
                _defense.text = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.MAGIC");
                _attackBg.color = new Color(210f / 255, 28f / 255, 1f, 100f / 255);
            }
            else
            {
                _defense.text = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.PHYSICAL");
                _attackBg.color = new Color(238f / 255, 211f / 255, 26f / 255, 100f / 255);
            }
        }
        if (null != _offense)
            _offense.text = cfg._attackRange.ToString();

        if (null != _move)
            _move.text = cfg._moveRange.ToString();

        if (null!= _StrongPeriod)
        {
            _StrongPeriod.text = Language.Instance.GetText("STRINGS.CONFIG.MOBA_HEROINFO." + cfg._strongPeriod.ToString().ToUpper());
        }

        if (null != _majorSingle)
        {
            if (cfg._role.Count == 1)
            {
                _majorSingle.SetActive(true);
                _majorDouble.SetActive(false);

                if (null != _majorIcon)
                    _majorIcon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + cfg._role[0]._role.ToString());
                _majorName.text = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CHARACTER." + cfg._role[0]._role.ToString());

                if (null != _majorValue)
                    _majorValue.text = cfg._role[0]._roleAbility.ToString();
            }
            else if (cfg._role.Count == 2)
            {
                _majorSingle.SetActive(false);
                _majorDouble.SetActive(true);

                if(null != _majorIcon1)
                    _majorIcon1.sprite = ResourceManager.FindSprite("skill", "icon_character_" + cfg._role[0]._role.ToString());
                _majorName1.text = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CHARACTER." + cfg._role[0]._role.ToString());
                if (null != _majorIcon2)
                    _majorIcon2.sprite = ResourceManager.FindSprite("skill", "icon_character_" + cfg._role[1]._role.ToString());
                _majorName2.text = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CHARACTER." + cfg._role[1]._role.ToString());

                if (null != _majorValue1)
                    _majorValue1.text = cfg._role[0]._roleAbility.ToString();

                if (null != _majorValue2)
                    _majorValue2.text = cfg._role[1]._roleAbility.ToString();
            }
        }

        //if (null != _levelGO)
        //    Utility.SetActive(_levelGO, data != null);
        //if (null != _level)
        //    _level.text = data == null ? "1" : data._mobaPlayerChampionNew.Level.ToString();

        if (null != _hp)
            _hp.text = (cfg._hp._base + " + <color=#FFC613>" + cfg._hp._add + "/Lv</color>");
        if (null != _ad)
            _ad.text = (cfg._ad._base + " + <color=#FFC613>" + cfg._ad._add + "/Lv</color>");
        if (null != _ap)
            _ap.text = (cfg._ap._base + " + <color=#FFC613>" + cfg._ap._add + "/Lv</color>");
        if (null != _def)
            _def.text = (cfg._def._base + " + <color=#FFC613>" + cfg._def._add + "/Lv</color>");
        if (null != _res)
            _res.text = (cfg._res._base + " + <color=#FFC613>" + cfg._res._add + "/Lv</color>");
        if (null != _moveRange)
            _moveRange.text = cfg._moveRange.ToString();
        if (null != _atkRange)
            _atkRange.text = cfg._attackRange.ToString();
    }
}
