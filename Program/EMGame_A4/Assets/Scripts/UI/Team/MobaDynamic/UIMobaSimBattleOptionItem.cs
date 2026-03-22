using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIMobaSimBattleOptionItem : MonoBehaviour
{
    public Button _btnFight, _btnEscape, _btnGiveUp, _btnGrabLane, _btnFightAndEscape, _btnFullOutput, _btnCounterAttack;

    protected UIMobaSimBattle _battle;
    protected LuaManager.CfgMobaBattleOption _optionData;
    protected int _index;

    void Awake()
    {
        _btnFight.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFightClick);
        _btnEscape.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnEscapeClick);
        _btnGiveUp.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnGiveUpClick);
        _btnGrabLane.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnGrabLaneClick);
        _btnFightAndEscape.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFightAndEscapeClick);
        _btnFullOutput.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFullOutputClick);
        _btnCounterAttack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCounterAttackClick);
    }

    public void Show(UIMobaSimBattle battle, LuaManager.CfgMobaBattleOption optionData, int index)
    {
        _battle = battle;
        _optionData = optionData;
        _index = index;

        string[] param = optionData.effect[index].Split('_');
        EMMobaBattleOptionEffect effect = (EMMobaBattleOptionEffect)Enum.Parse(typeof(EMMobaBattleOptionEffect), param[0]);

        for (int i = 0; i < transform.childCount; i ++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }

        Transform target = transform.Find(effect.ToString());
        target.gameObject.SetActive(true);
        target.Find("Text").GetComponent<Text>().ShowText(optionData.option[index]);
        target.GetComponent<UIMobaSimBattleOptionDetail>().Show(battle, optionData, index);
    }

    public void Invoke()
    {
        int index = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if(transform.GetChild(i).gameObject.activeSelf)
            {
                index = i;
                break;
            }
        }

        switch(index)
        {
            case 0: OnFightClick(); break;
            case 1: OnEscapeClick(); break;
            case 2: OnGiveUpClick(); break;
            case 3: OnGrabLaneClick(); break;
            case 4: OnFightAndEscapeClick(); break;
            case 5: OnFullOutputClick(); break;
            case 6: OnCounterAttackClick(); break;
        }
    }

    void OnFightClick()
    {
        MobaGame.Instance.EventController.AddEventChoice(_index);
        _battle._selfOptionIndex = _index;
        _battle.OnClickAttack();
    }

    void OnEscapeClick()
    {
        MobaGame.Instance.EventController.AddEventChoice(_index);
        _battle._selfOptionIndex = _index;
        _battle.OnClickEscape();
    }

    void OnGiveUpClick()
    {
        MobaGame.Instance.EventController.AddEventChoice(_index);
        _battle._selfOptionIndex = _index;
        _battle.OnClickBack();
    }

    void OnGrabLaneClick()
    {
        MobaGame.Instance.EventController.AddEventChoice(_index);
        _battle._selfOptionIndex = _index;

        //清兵
        _battle._game._map._creepManager.ClearRangeCreep(_battle._defenders[0].Position, 1, _battle._defenders[0]._sideD);

        //击杀
        //foreach (var player in _battle._defenders)
        //{
        //    MobaCorePlayer killer = _battle._attackers[Utility.Random(_battle._game._random, 0, _battle._attackers.Count)];
        //    player.Damage(killer, float.MaxValue);
        //}
        _battle.OnClickBack();
    }

    void OnFightAndEscapeClick()
    {
        MobaGame.Instance.EventController.AddEventChoice(_index);

        _battle._selfOptionIndex = _index;

        _battle.FightAndEscape(_optionData);

        _battle.OnClickAttack();
    }

    void OnFullOutputClick()
    {
        MobaGame.Instance.EventController.AddEventChoice(_index);
        _battle._selfOptionIndex = _index;

        _battle.FullOutput(true, _optionData);

        _battle.OnClickAttack();

    }

    void OnCounterAttackClick()
    {
        MobaGame.Instance.EventController.AddEventChoice(_index);
        _battle._selfOptionIndex = _index;

        _battle.CounterAttack(true, _optionData);

        _battle.OnClickAttack();

    }
}
