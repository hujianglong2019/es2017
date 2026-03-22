using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UITeamTacticsDevelopHereIcon : MonoBehaviour
{
    public Image _icon;
    public Text _level;
    public Image _bg;
    public Text _name;
    public Image _iconBg;
    public UISkillUnderstandDetaillHint _hint;

    public GameObject _select, _conflict;

    public void Show(EMTeamMember.MemberSkillItem item)
    {
        Utility.SetActive(gameObject, true);

        if (_hint != null)
            _hint.SetSkill(item);

        if (null != _level)
        {
            if ((item.type == EMMobaUnderstandType.HeroCharacter || item.type == EMMobaUnderstandType.HeroSpecified) && item.level > 0)
            {
                _level.ShowText("Lv " + item.level.ToString());
                if (null != _bg)
                    Utility.SetActive(_bg.gameObject, true);
            }
            else
            {
                _level.ShowText("");
                if (null != _bg)
                    Utility.SetActive(_bg.gameObject, false);
            }
        }

        if(item.IsSpecifiedHeroUnderstand)
        {
            LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(int.Parse(item.param));
            _icon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", hero.image, Vector2.zero);
            if (null != _name)
            {
                _name.ShowText(item.GetName());
            }
            if (null != _bg)
                _bg.color = new Vector4(98 / 255f, 205 / 255f, 231 / 255f, 200 / 255f);
        }
        else
        {
            if (item.type == EMMobaUnderstandType.HeroCharacter)
            {
                if (null != _name)
                {
                    _name.ShowText(item.GetName());
                }
                _icon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + item.param);

                if (null != _bg)
                    _bg.color = new Vector4(98 / 255f, 205 / 255f, 231 / 255f, 200 / 255f);
            }
            else
            {
                if (null != _name)
                {
                    _name.ShowText(item.GetName());
                }
                _icon.sprite = ResourceManager.FindSprite("skill", "icon_skill_" + item.type.ToString());

                if (null != _bg)
                    _bg.color = new Vector4(112 / 255f, 75 / 255f, 177 / 255f, 200 / 255f);
            }
        }

        if (null != _select)
            Utility.SetActive(_select, false);
        if (null != _conflict)
            Utility.SetActive(_conflict, false);
    }

    /// <summary>
    /// 技巧理解用 带冲突判断的Show
    /// </summary>
    /// <param name="item"></param>
    /// <param name="heroID"></param>
    /// <param name="selectedItems"></param>
    public bool Show(EMTeamMember.MemberSkillItem item, EMTeamMember.MemberSkillItem hero, List<EMTeamMember.MemberSkillItem> selectedItems)
    {
        Show(item);

        if (null == hero)
        {
            Conflict(false);
            return false;
        }
        else
        {
            bool conflict = true;
            //与英雄定位的冲突
            if (hero.IsSpecifiedHeroUnderstand)
            {
                LuaManager.CfgChampions heroCfg = LuaManager.Instance._cfgGetHeroData(int.Parse(hero.param));
                foreach (var idle in heroCfg.role)
                {
                    EMCharacter character = (EMCharacter)Enum.Parse(typeof(EMCharacter), idle);
                    if (LuaManager.Instance.IsUnderstandingMatching(character, item.type))
                    {
                        conflict = false;
                        break;
                    }
                }
            }
            else
            {
                EMCharacter character = (EMCharacter)Enum.Parse(typeof(EMCharacter), hero.param);
                if (LuaManager.Instance.IsUnderstandingMatching(character, item.type))
                {
                    conflict = false;
                }
            }
            //理解材料间的冲突
            if ((int)item.type > 10)
            {
                conflict = false;
            }
            else
            {
                foreach (var i in selectedItems)
                {
                    if ((int)i.type < 10 && i.type != item.type)
                    {
                        conflict = true;
                        break;
                    }
                }
            }
            Conflict(conflict);

            return conflict;
        }
    }

    public void Select(bool select)
    {
        if(null != _select)
            Utility.SetActive(_select, select);
    }

    public void Conflict(bool conflict)
    {
        if (null != _conflict)
            Utility.SetActive(_conflict, conflict);
    }

    public void SetIconBgColor(Color color)
    {
        if(null != _iconBg)
        {
            _iconBg.color = color;
        }
    }
}
