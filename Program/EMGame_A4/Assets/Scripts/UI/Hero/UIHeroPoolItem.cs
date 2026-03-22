using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class UIHeroPoolItem : MonoBehaviour, IPointerClickHandler
{
    public bool _isCareer;
    public Image _icon;
    public Text _name, _level;
    public Image _bg, _bgKuang;

    public Text _exp;

    public UICommunicationTrainHeroSelectCharacter _character;

    public GameObject _select;

    public UIHeroDetailHint _hint;

    public GameObject _hide;

    private UnityAction<int> _clickCallback;

    void SetHeroInfoActive(bool active)
    {
        if(null != _icon)
            Utility.SetActive(_icon.gameObject, active);
        if(null != _name)
            Utility.SetActive(_name.gameObject, active);
        if(null != _level)
            Utility.SetActive(_level.gameObject, active);
        if (null != _bg)
            Utility.SetActive(_bg.gameObject, active);
        if (null != _bgKuang)
            Utility.SetActive(_bgKuang.gameObject, active);
        if (null != _hint)
            Utility.SetActive(_hint.gameObject, active);
        if (null != _hide)
            Utility.SetActive(_hide.gameObject, active);
        if (null != _character)
            Utility.SetActive(_character.gameObject, !active);
    }

    public void Select(bool select)
    {
        if (null != _select)
            Utility.SetActive(_select, select);
    }

    public void Show(EMTeamMember.MemberSkillData hero, bool showHide = false, EMTeamMember member = null, string character = null, bool showExp = false)
    {
        if (null != hero)
        {
            SetHeroInfoActive(true);

            if (_isCareer)
            {
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)hero.id);
                if (null != _icon)
                    _icon.sprite = cfgHero._image;
                if (null != _name)
                    _name.ShowText(cfgHero._name);
            }
            else
            {
                LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(hero.id);
                if (null != _icon)
                    _icon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", cfgHero.image, Vector2.zero);
                if (null != _name)
                    _name.ShowText(cfgHero.name);
            }

            if (null != _level)
                _level.ShowText("STRINGS.UI.MOBA_BP.HEROLEVEL" + hero.level);

            if (null != _bg)
            {
                _bg.color = GetColorByHeroLevel(hero.level);
                foreach (var bg in _bg.GetComponentsInChildren<Image>())
                {
                    bg.color = _bg.color;
                }
            }

            if(null != _bgKuang)
            {
                _bgKuang.color = GetColorByHeroLevel(hero.level);
            }

            if (null != _hint)
            {
                _hint.SetHero(null, hero.id);
            }

            if (null != _hide)
            {
                if (showHide && null != member && member.IsPlayerMember())
                    Utility.SetActive(_hide, member.GetHeroSkillLevelFade(hero.id) < hero.level);
                else
                    Utility.SetActive(_hide, false);
            }
        }
        else
        {
            SetHeroInfoActive(false);

            if(null != _character)
            {
                _character.Show(character);
            }
        }

        if(null != _exp)
        {
            Utility.SetActive(_exp.gameObject, showExp);

            if (null != member)
            {
                if(null != hero)
                    _exp.text = member.GetTargetHeroUnderstandExp(hero.id.ToString()).ToString();
                else if(null != character)
                    _exp.text = member.GetTargetHeroUnderstandExp(character).ToString();
            }
        }
    }

    public static Color GetColorByHeroLevel(int level)
    {
        Color c = Color.white;
        switch(level)
        {
            case 0: //新手
                c = new Color(86f / 255, 89f / 255, 104f / 255, 1);
                break;
            case 1: //路人王
                c = new Color(77f / 255, 156f / 255, 54f / 255, 1);
                break;
            case 2: //职业级
                c = new Color(40f / 255, 160f / 255, 147f / 255, 1);
                break;
            case 3: //顶尖级
                c = new Color(33f / 255, 125f / 255, 192f / 255, 1);
                break;
            case 4: //王者级
                c = new Color(130f / 255, 44f / 255, 201f / 255, 1);
                break;
            case 5: //传奇级
                c = new Color(201f / 255, 113f / 255, 45f / 255, 1);
                break;
        }
        return c;
    }

    public void RegisterClickCallback(UnityAction<int> callback)
    {
        _clickCallback = callback;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        int index = 0;
        if(null != _clickCallback && int.TryParse(gameObject.name, out index))
        {
            _clickCallback(index);
        }
    }
}
