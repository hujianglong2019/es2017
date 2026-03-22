using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UICupIcon : MonoBehaviour {

    public Image _icon;
    public Image _iconBg;
    public Image _iconSimple;
    public Text _name;
    public Text _time;
    public Text _abbreviation;
    public Text _description;
    public ScrollRect _descriptionScroll;
    public Text _descriptionRule;
    public TMP_Text _descriptionRulePro;
    public ScrollRect _descriptionRuleScroll;
    public Text _qulifier;
    public TMP_Text _qulifierPro;
    public ScrollRect _qulifierScroll;
    public Text _value;
    public Image _valueIcon;
    public UIOverallStar _bonusLevel, _challengeLevel, _fansLevel;
    public Text _rank1Bonus, _rank2Bonus, _rank3Bonus;
    public Text _teamCount;
    public Text _totalBonus;
    public Text _rank3Text;
    public GameObject _rank3;

    [HideInInspector]
    public LuaManager.CfgCup _cfgCup;

    private int _cupID;

    public void Show(int id)
    {
        _cupID = id;

        _cfgCup = LuaManager.Instance.GetCup(id);

        if(null != _icon)
        {
            _icon.sprite = ResourceManager.FindSprite("UI/cuplogo/" + _cfgCup.icon, _cfgCup.icon);
        }

        if(null != _iconBg)
        {
            string[] str = _cfgCup.icon.Split('_');
            string bgName = "cup_" + str[2] + "_" + str[3];
            _iconBg.sprite = ResourceManager.FindSprite("UI/cuplogoBg", bgName);
        }

        if(null != _iconSimple)
        {
            _iconSimple.sprite = ResourceManager.FindSprite("UI/cup", _cfgCup.icon);
        }

        if(null != _time)
        {
            EMCup cup = EMCup.GetCup(id);
            _time.text = Utility.FormatDateTime(new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1).AddDays(cup.day - 1)) + "-" +
                Utility.FormatDateTime(new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1).AddDays(cup.day + cup.time - 1));
        }

        if(null != _name)
        {
            _name.ShowText(_cfgCup.name);
        }

        if(null != _abbreviation)
        {
            _abbreviation.text = _cfgCup.abbreviation;
        }

        if(null != _description)
        {
            _description.ShowText(_cfgCup.description);
        }

        if(null != _descriptionRule)
        {
            _descriptionRule.ShowText(_cfgCup.descriptionRule);
        }

        if(null != _descriptionRulePro)
        {
            _descriptionRulePro.text = Language.Instance.GetText(_cfgCup.descriptionRule);
        }

        if(null != _qulifier)
        {
            if (null != _cfgCup.qulifier)
                _qulifier.ShowText(_cfgCup.qulifier);
            else
            {
                LuaManager.CfgCup cfg = LuaManager.Instance.GetCup(id);
                if(null != cfg)
                {
                    _qulifier.ShowText(cfg.qulifier);
                }
                else
                {
                    _qulifier.ShowText("");
                }
            }
        }

        if(null != _qulifierPro)
        {
            if(null != _cfgCup.qulifier)
                _qulifierPro.text = Language.Instance.GetText(_cfgCup.qulifier);
            else
            {
                LuaManager.CfgCup cfg = LuaManager.Instance.GetCup(id);
                if (null != cfg)
                {
                    _qulifierPro.text = Language.Instance.GetText(cfg.qulifier);
                }
                else
                {
                    _qulifierPro.text = "";
                }
            }
        }

        if(null != _value)
        {
            _value.ShowText("STRINGS.UI.CHAMPION." + _cfgCup.type.ToString().ToUpper());
        }

        if(null != _valueIcon)
        {
            _valueIcon.sprite = ResourceManager.FindSprite("UI/cup", "cup_" + _cfgCup.type.ToString().ToLower());
        }

        if(null != _bonusLevel)
        {
            _bonusLevel.Show(1f, _cfgCup.bonusLevel / 5);
        }

        if (null != _challengeLevel)
        {
            _challengeLevel.Show(1f, _cfgCup.challengeLevel / 5);
        }

        if (null != _fansLevel)
        {
            _fansLevel.Show(1f, _cfgCup.fansLevel / 5);
        }

        if(null != _rank1Bonus)
        {
            _rank1Bonus.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cfgCup.bonus * _cfgCup.bonusRate[0]), GameConst.CurrencyType(), false);
        }

        if (null != _rank2Bonus)
        {
            _rank2Bonus.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cfgCup.bonus * _cfgCup.bonusRate[1]), GameConst.CurrencyType(), false);
        }

        if (null != _rank3Bonus)
        {
            if (_cfgCup.bonusRate.Length < 3 || _cfgCup.bonusRate[2] == 0)
            {
                _rank3.SetActive(false);
            }
            else
            {
                _rank3.SetActive(true);
                if (LuaManager.Instance.GetCupPhase(_cfgCup.phase[_cfgCup.phase.Count - 1][0]).type == EMCupCompetitionType.KnockOut)
                {
                    _rank3Bonus.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cfgCup.bonus * _cfgCup.bonusRate[2] / 2), GameConst.CurrencyType(), false);
                    _rank3Text.text = "3rd/4th";
                }
                else
                {
                    _rank3Bonus.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cfgCup.bonus * _cfgCup.bonusRate[2]), GameConst.CurrencyType(), false);
                    _rank3Text.text = "3rd";
                }
            }
        }

        if(null != _totalBonus)
        {
            _totalBonus.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_cfgCup.bonus), GameConst.CurrencyType(), false);
        }

        if(null != _teamCount)
        {
            int count = 0;

            for (int i = 0; i < _cfgCup.phase[0].Length; i++)
            {
                LuaManager.CfgCupPhase cfgPhase = LuaManager.Instance.GetCupPhase(_cfgCup.phase[0][i]);
                count += cfgPhase.teamCount;
            }

            _teamCount.text = count.ToString();
        }

        gameObject.SetActive(true);
    }

    public void OpenUICup()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Cup, UIManager.CanvasType.normal, _cupID);
    }

    void Update()
    {
        if (null != _descriptionScroll)
        {
            Vector2 size = _descriptionScroll.content.sizeDelta;
            size.y = _description.GetComponent<RectTransform>().sizeDelta.y;
            _descriptionScroll.content.sizeDelta = size;
        }

        if (null != _descriptionRuleScroll)
        {
            Vector2 size = _descriptionRuleScroll.content.sizeDelta;
            if (null != _descriptionRule)
            {
                size.y = _descriptionRule.GetComponent<RectTransform>().sizeDelta.y;
            }
            else if(null != _descriptionRulePro)
            {
                size.y = _descriptionRulePro.GetComponent<RectTransform>().sizeDelta.y;
            }
            _descriptionRuleScroll.content.sizeDelta = size;
        }

        if (null != _qulifierScroll)
        {
            Vector2 size = _qulifierScroll.content.sizeDelta;
            if(null != _qulifier)
                size.y = _qulifier.GetComponent<RectTransform>().sizeDelta.y;
            else if(null != _qulifierPro)
                size.y = _qulifierPro.GetComponent<RectTransform>().sizeDelta.y;
            _qulifierScroll.content.sizeDelta = size;
        }
    }
}
