using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIMobaSimBattleOptionViewer : MonoBehaviour
{
    public UIMobaSimBattleOptionDetail _selfOption, _opOption;
    public RectTransform _escape;
    public GameObject _escapeBg;
    public Text _escapeText;
    public float _escapeAnimSpeed = 1000;

    protected UIMobaSimBattle _battle;
    private RectTransform _target;
    private float _timer;

    public void Show(UIMobaSimBattle battle)
    {
        _battle = battle;

        Utility.SetActive(_escape.gameObject, false);
        Utility.SetActive(_escapeBg, true);

        _selfOption.Show(battle, LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, battle._mobaEvent._type, battle.IsPlayerAttack), battle._selfOptionIndex);
        _opOption.Show(battle, LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, battle._mobaEvent._type, !battle.IsPlayerAttack), battle._opOptionIndex);
    }

    public void Refresh()
    {
        if (!string.IsNullOrEmpty(_selfOption._escapeCounter.text))
            _selfOption._escapeCounter.text = _battle._fightAndEscapeRounds.ToString();
        else if(!string.IsNullOrEmpty(_opOption._escapeCounter.text))
            _opOption._escapeCounter.text = _battle._fightAndEscapeRounds.ToString();
    }

    public void EndBattle()
    {
        if(_battle._fightAndEscapeRounds == 0)
        {
            _escape.anchoredPosition = new Vector2(0, -345);
            _escape.gameObject.SetActive(true);
            _timer = 1;
            if (!_battle.IsPlayerAttack)
            {
                _escapeText.ShowText("STRINGS.UI.SIM_MOBA.SIMBATTLE.SELFESCAPED");
                _selfOption._optionDetail.ShowText("");
                _selfOption._escapeCounter.text = "";
                _target = _selfOption.GetComponent<RectTransform>();
            }
            else
            {
                _escapeText.ShowText("STRINGS.UI.SIM_MOBA.SIMBATTLE.OPESCAPED");
                _opOption._optionDetail.ShowText("");
                _opOption._escapeCounter.text = "";
                _target = _opOption.GetComponent<RectTransform>();
            }
        }
    }

    void Update()
    {
        if(_escape.gameObject.activeSelf && _escapeBg.activeSelf)
        {
            if (_timer > 0)
            {
                _timer -= Time.deltaTime;
            }
            if (_timer <= 0)
            {
                _escape.anchoredPosition = Vector2.MoveTowards(_escape.anchoredPosition, _target.anchoredPosition, _escapeAnimSpeed * Time.deltaTime);
                if(Vector2.Distance(_escape.anchoredPosition, _target.anchoredPosition) < 3)
                {
                    _escape.anchoredPosition = _target.anchoredPosition;
                    _escapeBg.SetActive(false);
                }
            }
        }
    }
}
