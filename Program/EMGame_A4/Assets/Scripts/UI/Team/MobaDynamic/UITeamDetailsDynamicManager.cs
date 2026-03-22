using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UITeamDetailsDynamicManager : SingletonMonoBehaviour<UITeamDetailsDynamicManager>
{
    public UITeamTacticMOBADynamicManagerInGame _tactic;
    public UITeamStatisticMoba _statistic;
    public UITeamEconomicDynamic _economic;
    public MobaUIGameLoggerDetail _loggerDetail;
    public MobaUIRecord _record;
    public UIFinishMatch _finishMatch;
    public SimUIGameEndResult _gameResult;
    public UIMobaSimBattle _battle;
    public UIMobaSimBattleNew _battleNew;
    public UIMobaDynamicTacticSetting _tacticSetting;

    protected List<GameObject> _allUI;

    protected override void Awake()
    {
        base.Awake();

        _allUI = new List<GameObject>();

        _tactic = GameObject.Instantiate(_tactic);
        _tactic.transform.SetParent(this.transform);
        _tactic.transform.localScale = Vector3.one;
        _tactic.transform.localPosition = Vector3.zero;
        _tactic.gameObject.SetActive(false);
        _allUI.Add(_tactic.gameObject);

        _statistic = GameObject.Instantiate(_statistic);
        _statistic.transform.SetParent(this.transform);
        _statistic.transform.localScale = Vector3.one;
        _statistic.transform.localPosition = Vector3.zero;
        _statistic.gameObject.SetActive(false);
        _allUI.Add(_statistic.gameObject);

        _economic = GameObject.Instantiate(_economic);
        _economic.transform.SetParent(this.transform);
        _economic.transform.localScale = Vector3.one;
        _economic.transform.localPosition = Vector3.zero;
        _economic.gameObject.SetActive(false);
        _allUI.Add(_economic.gameObject);

        _loggerDetail = GameObject.Instantiate(_loggerDetail);
        _loggerDetail.transform.SetParent(this.transform);
        _loggerDetail.transform.localScale = Vector3.one;
        _loggerDetail.transform.localPosition = Vector3.zero;
        _loggerDetail.gameObject.SetActive(false);
        _allUI.Add(_loggerDetail.gameObject);

        _record = GameObject.Instantiate(_record);
        _record.transform.SetParent(this.transform);
        _record.transform.localScale = Vector3.one;
        _record.transform.localPosition = Vector3.zero;
        _record.gameObject.SetActive(false);
        _allUI.Add(_record.gameObject);

        _finishMatch = GameObject.Instantiate(_finishMatch);
        _finishMatch.transform.SetParent(this.transform);
        _finishMatch.transform.localScale = Vector3.one;
        _finishMatch.transform.localPosition = Vector3.zero;
        _finishMatch.gameObject.SetActive(false);
        _allUI.Add(_finishMatch.gameObject);

        _gameResult = Instantiate(_gameResult);
        _gameResult.transform.SetParent(this.transform);
        _gameResult.transform.localScale = Vector3.one;
        _gameResult.transform.localPosition = Vector3.zero;
        _gameResult.gameObject.SetActive(false);
        _allUI.Add(_gameResult.gameObject);

        _tacticSetting = Instantiate(_tacticSetting);
        _tacticSetting.transform.SetParent(this.transform.parent);
        _tacticSetting.transform.SetAsLastSibling();
        _tacticSetting.transform.localScale = Vector3.one;
        _tacticSetting.transform.localPosition = Vector3.zero;
        _tacticSetting.gameObject.SetActive(false);
        _allUI.Add(_tacticSetting.gameObject);

//        if (GameManager.Exists)
//        {
//            _battle = Instantiate(_battle);
//            _battle.transform.SetParent(this.transform.parent);
//            _battle.transform.SetAsLastSibling();
//            _battle.transform.localScale = Vector3.one;
//            _battle.transform.localPosition = Vector3.zero;
//            _battle.gameObject.SetActive(false);
//            _allUI.Add(_battle.gameObject);
//        }
//
//        _battleNew = Instantiate(_battleNew);
//        _battleNew.transform.SetParent(this.transform.parent);
//        _battleNew.transform.SetAsLastSibling();
//        _battleNew.transform.localScale = Vector3.one;
//        _battleNew.transform.localPosition = Vector3.zero;
//        _battleNew.gameObject.SetActive(false);
//        _allUI.Add(_battle.gameObject);
    }

    public void HideAll()
    {
        foreach(var ui in _allUI)
        {
            ui.SetActive(false);
        }

        MobaGame.Instance.ShowBlurEffect(false);
    }

    public void Init()
    {
        _economic.ActionListeners();
        _loggerDetail._logger.Clear();
    }

    public void ShowTactic(MobaCoreTeam team, List<MobaTaskSequence> tacticSequences,int useIndex)
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();
        _tactic.gameObject.SetActive(true);
        MobaGame.Instance.ShowBlurEffect(true);
        _tactic.Show(team,tacticSequences, useIndex);
    }

    public void ShowStatistic()
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();
        _statistic.gameObject.SetActive(true);
        _statistic.Show();
    }

    public void ShowRecord()
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();

        _record.Open();
    }

    public void ShowLoggerSetting()
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();

        _loggerDetail.Open();
    }

    public void ShowGameResult()
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();

        _gameResult.Show();
    }

    public void ShowEconomic()
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();
        _economic.gameObject.SetActive(true);
        _economic.Show();
    }

    public void ShowTacticSettings()
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();
        _tacticSetting.gameObject.SetActive(true);
        _tacticSetting.Show();
    }

    public void ShowBattleChoice(MobaCoreGame game, MobaEvent mobaEvent)
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();
        MobaUIController.Instance.gameObject.SetActive(false);

        if (MobaGame.Instance._tickNoWaitTime || MobaGame.Instance._inReplay)
        {
            _battle.gameObject.SetActive(true);
            _battle.ShowChoice(game, mobaEvent);
        }
        else
        {
            StartCoroutine(ShowBattleChoiceCO(game, mobaEvent));
        }
    }

    IEnumerator ShowBattleChoiceCO(MobaCoreGame game, MobaEvent mobaEvent)
    {
        Vector2 pos = game._map._creepManager.GetLaneCreepPosition(mobaEvent._team, mobaEvent._lane);
        MobaGame.Instance._gameRender._mapRender.ShowBattleChoiceEffect((int)pos.x, (int)pos.y);
        yield return new WaitForSeconds(1);
        _battle.gameObject.SetActive(true);
        _battle.ShowChoice(game, mobaEvent);
        MobaGame.Instance._gameRender._mapRender.HideBattleChoiceEffect();
        yield break;
    }

    public void ShowBattle(MobaCoreGame game, MobaEvent mobaEvent)
    {
        if (GameManager.Instance._gameMode == GameMode.Career)
        {
            _battle.enabled = false;
            _battle.gameObject.SetActive(true);
            _battle.transform.Find("Warchess").gameObject.SetActive(true);
            _battle.transform.Find("Default").gameObject.SetActive(false);
            return;
        }

        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = false;
        }

        HideAll();
        MobaUIController.Instance.gameObject.SetActive(false);

        if (MobaGame.Instance._tickNoWaitTime || MobaGame.Instance._inReplay)
        {
            _battle.gameObject.SetActive(true);
            _battle.Show(game, mobaEvent);
        }
        else
        {
            StartCoroutine(ShowBattleCO(game, mobaEvent));
        }
    }

    public void HideBattle()
    {
        if(null != _battle)
            _battle.gameObject.SetActive(false);
        if (null != _battleNew)
            _battleNew.gameObject.SetActive(false);
    }

    IEnumerator ShowBattleCO(MobaCoreGame game, MobaEvent mobaEvent)
    {
        Vector2 pos = game._map._creepManager.GetLaneCreepPosition(mobaEvent._team, mobaEvent._lane);
        MobaGame.Instance._gameRender._mapRender.ShowBattleEffect((int)pos.x, (int)pos.y);
        yield return new WaitForSeconds(1);
        _battle.gameObject.SetActive(true);
        _battle.Show(game, mobaEvent);
        MobaGame.Instance._gameRender._mapRender.HideBattleEffect();
        yield break;
    }

    public void ShowBattleNew(MobaCoreGame game, MobaEvent mobaEvent)
    {
        HideAll();
        MobaUIController.Instance.gameObject.SetActive(false);

        if (MobaGame.Instance._tickNoWaitTime || MobaGame.Instance._inReplay)
        {
            _battleNew.gameObject.SetActive(true);
            _battleNew.Show(game, mobaEvent);
        }
        else
        {
            StartCoroutine(ShowBattleNewCO(game, mobaEvent));
        }
    }

    IEnumerator ShowBattleNewCO(MobaCoreGame game, MobaEvent mobaEvent)
    {
        Vector2 pos = game._map._creepManager.GetLaneCreepPosition(mobaEvent._team, mobaEvent._lane);
        MobaGame.Instance._gameRender._mapRender.ShowBattleEffect((int)pos.x, (int)pos.y);
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_BattleHint, false, 0);
        yield return new WaitForSeconds(1);
        _battleNew.gameObject.SetActive(true);
        _battleNew.Show(game, mobaEvent);
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_BattlePanel, false, 0);
        MobaGame.Instance._gameRender._mapRender.HideBattleEffect();
        yield break;
    }

    public void Close()
    {
        if (MobaUIMain.Instance.End)
            return;

        HideAll();
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = true;
        }
    }
}
