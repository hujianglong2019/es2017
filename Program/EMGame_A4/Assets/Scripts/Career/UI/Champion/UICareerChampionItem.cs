using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UICareerChampionItem : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public Image _icon;
    public Text _name, _level;
    public Image _bg;
    public bool _changeAllBg;
    public Text _exp;
    public UICareerChampionHint _hint;
    public GameObject _select;
    public GameObject _disable;

    private uint _heroID;
    public uint heroID
    {
        get
        {
            return _heroID;
        }
    }

    public string heroStr
    {
        private set;
        get;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_select != null)
            Utility.SetActive(_select, true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_select != null)
            Utility.SetActive(_select, false);
    }

    public void Show(uint hero, int level, EMCareerRole role = null)
    {
        Show(hero.ToString(), level, role);
    }

    public void Show(string hero, int level, EMCareerRole role = null)
    {
        heroStr = hero;
        _heroID = 0;
        if(uint.TryParse(hero, out _heroID))
        {
            CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion(heroID);
            if(null != cfg)
            {
                if(null != _icon)
                    _icon.sprite = cfg._image;
                if(null != _name)
                    _name.text = XL.Game.Language.Language.Instance.GetText(cfg._name);
            }
            if (null != _level)
                _level.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.HEROLEVEL" + level);
        }
        else
        {
            if (null != _icon)
                _icon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + hero);
            if (null != _name)
                _name.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + hero);
            if (null != _level)
                _level.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.HEROLEVEL" + level);
                //_level.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.CHAMPION.COMMON");
        }

        if (null != _bg)
        {
            Color color = UIHeroPoolItem.GetColorByHeroLevel(level);
            if (_changeAllBg)
            {
                foreach (var bg in _bg.GetComponentsInChildren<Image>())
                {
                    bg.color = new Color(color.r, color.g, color.b, bg.color.a);
                }
            }
            else
            {
                _bg.color = new Color(color.r, color.g, color.b, _bg.color.a);
            }
        }
        if(null != _exp)
        {
            if(null != role)
            {
                _exp.text = role.GetHeroUnderstand(hero).ToString();
            }
        }

        if (null != _hint)
            _hint.SetHero(heroID);

        if (_select != null)
            Utility.SetActive(_select, false);
    }

    public void SetDisable(bool disable)
    {
        if (null != _disable)
            Utility.SetActive(_disable, disable);
    }
}
