using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UINextDay : UIBase
{
    public RectTransform _continueProcess;
    public Button _btnManager;

    private int _startY = -286;
    private int _hideY  = -800;
    private int _currentY;

    private DateTime _startDate;
    private int _simDayCount = 30;

    [HideInInspector]
    public int _totalStep = 13;
    [HideInInspector]
    public int _currentStep;

    private float _stepTime = 0.02f;
    private bool _bPause;

    public UIScrollView2 _nextDayItems;
    private Vector2 _nextDayItemsPosition;

    private bool _needReload = false; //计数满一轮后重置scroll

    protected override void Awake()
    {
        _continueProcess.anchoredPosition = new Vector2(0, _hideY);
        _nextDayItems.Init(new UIScrollView2.ItemUpdateDeleget(OnUpdateNextDayItem));
        _btnManager.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickManager);
    }

    public void OnClickManager()
    {
        _bPause = true;
        _stepTime = 0f;
    }

    bool OnUpdateNextDayItem(bool init,int index,GameObject obj)
    {
        if (init)
            return false;

        if (index >= _simDayCount)
            return false;

        DateTime date = _startDate.AddDays(index-2);
        obj.GetComponent<UINextDayItem>().Show(this,date);

        return true;
    }

    IEnumerator GameSim()
    {
        //模拟暂定 1.有要处理的对话 有必须回复的邮件
        if(GameManager.Instance._game._dialogEventManager._dialogEvents.Count > 0 || GameManager.Instance._game._emailManager.GetEmaiUnRespondCount() > 0)
        {
            BtnClose();
            yield break;
        }

        //模拟暂定 2.今天比赛
        if (GameManager.Instance._simPlayMatch)
        {
            DateTime CurrentDate = GameManager.Instance._game.CurrentDate;
            EMMatch match = GameManager.Instance._game.GetPlayerTeamMatch(CurrentDate);
            if (match != null)
            {
                BtnClose();
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.PerGame, UIManager.CanvasType.normal, match, true);
                yield break;
            }
        }

        GameManager.Instance._game.SimCupKnockOut((match) => 
        {
            BtnClose();
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.PerGame, UIManager.CanvasType.normal, match, true);
        });

        GameManager.Instance._game.SimAddDay();

        _currentStep = 0;

        GameManager.Instance._game.SimResearch();
        GameManager.Instance._game.SimFpsTacticDevelop();

        if (GameManager.Instance._simCompetition)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 1;
            GameManager.Instance._game.SimCompetition();
        }

        if (GameManager.Instance._simFacility)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 2;
            GameManager.Instance._game.SimFalicity();
        }

        if (GameManager.Instance._simTraining)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 3;
            GameManager.Instance._game.SimTraining();
        }

        if (GameManager.Instance._simFinance)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 4;
            GameManager.Instance._game.SimFinance();
        }

        if (GameManager.Instance._simTeam)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 5;
            GameManager.Instance._game.SimTeam();
        }

        if(GameManager.Instance._simTeamMember)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 6;
            GameManager.Instance._game.SimTeamMember();
        }

        if (GameManager.Instance._simTransfer)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 7;
            GameManager.Instance._game.SimTransfer();
        }

        if(GameManager.Instance._simPeripheralProduct)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 8;
            GameManager.Instance._game.SimPeripheralProduct();
        }

        if(GameManager.Instance._simMediaPublicity)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 9;
            GameManager.Instance._game.SimMediaPublicity();
        }

        if(GameManager.Instance._simSponsor)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 10;
            GameManager.Instance._game.SimSponsor();
        }

        if (GameManager.Instance._simStaff)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 11;
            GameManager.Instance._game.SimStaff();
        }

        if (GameManager.Instance._simEvent)
        {
            yield return new WaitForSeconds(_stepTime);
            _currentStep = 12;
            GameManager.Instance._game.SimEvent();
        }

        GameManager.Instance._game.SimCommunication();

        if (GameManager.Instance._simTutorial)
        {
            GameManager.Instance._game.SimTutorial();
        }
        
        yield return new WaitForSeconds(_stepTime);
        _currentStep = 13;

        //刷新激活中的ui
        try
        {
            UIManager.Instance.RefreshActiveUI();
        }
        catch(Exception e)
        {
            Utility.LogError(e.StackTrace);
        }

        MoveNextDay();
    }

    void MoveNextDay()
    {
        if(_needReload)
        {
            _nextDayItemsPosition = _nextDayItems.GetStartPosition(0);
            _startDate = GameManager.Instance._game.CurrentDate;
            _nextDayItems.Reload(_simDayCount);
            _needReload = false;
        }

        DateTime curDate = GameManager.Instance._game.CurrentDate;

        AutoSave(curDate); //自动存档


        if (LuaManager.Instance._cfgSeasonEndDay.Contains(curDate.DayOfYear))//检查是否开始新赛季
        {
            DateTime time = curDate;
            while (!LuaManager.Instance._cfgSeasonStartDay.Contains(time.DayOfYear))
            {
                time = time.AddDays(1);
            }
            foreach (var item in GameManager.Instance._game._competition)
            {
                item.Value.NewSeason(time);
            }

            //开始新赛季后刷新转会期交易名单
            GameManager.Instance._game._transferManager.NewSeason();
        }


        TimeSpan dt = GameManager.Instance._game.CurrentDate.Subtract(_startDate);
        if(dt.Days > _simDayCount - 8)
            _needReload = true;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.nextdaymove, false, 0);
        _nextDayItemsPosition =  _nextDayItems.GetStartPosition(dt.Days);

        if(!_bPause)
        {
            StopCoroutine("GameSim");
            StartCoroutine("GameSim");
        }
        else
        {
            BtnClose();
        }
    }

    public void BtnClose()
    {
        _currentY = _hideY;
        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>()._btnContinue.interactable = true;

        if (GameManager.Instance._game._emailManager.GetEmaiUnRespondCount() > 0 || GameManager.Instance._game._emailManager.GetEmailUnreadCount() > 0)
        {
            (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain).OpenEmail();
            //UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Email, UIManager.CanvasType.normal);
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _stepTime = 0.1f;
        _bPause = false;

        _currentY = _startY;
        _nextDayItemsPosition = _nextDayItems.GetStartPosition(0);
        _startDate = GameManager.Instance._game.CurrentDate;
        _needReload = false;

        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>()._btnContinue.interactable = false;

        _nextDayItems.Reload(_simDayCount);

        StartCoroutine("GameSim");
    }

    protected override void Update()
    {
        Vector2 dy = Vector2.MoveTowards(_continueProcess.anchoredPosition, new Vector2(0, _currentY), 50);
        _continueProcess.anchoredPosition = dy;

        Vector2 pos = Vector2.MoveTowards(_nextDayItems.GetCurrentPosition(), _nextDayItemsPosition, Time.deltaTime * 100f/ _simDayCount);
        _nextDayItems.SetPosition(pos);

        if ( Mathf.Abs(_continueProcess.anchoredPosition.y - _hideY)<0.1f)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NextDay, this._canvasType);
        }
    }

    #region Auto Save

    private int _daysForAutoSave = 0;
    private int _mounthsForAutoSave = 0;

    void AutoSave(DateTime curDate)
    {
        _daysForAutoSave++;
        if (curDate.AddDays(-1).Month != curDate.Month)
        {
            _mounthsForAutoSave++;
        }

        int saveType = GameConst.CurrentAutoSaveType(); //0: 每天 1: 每周 2: 每两周 3: 每月 4: 每年 5:从不
        switch (saveType)
        {
            case 0:
                if(_daysForAutoSave >= 1)
                {
                    GameManager.Instance._saveSystem.AutoSave();
                    _daysForAutoSave = 0;
                }
                break;
            case 1:
                if(_daysForAutoSave >= 7)
                {
                    GameManager.Instance._saveSystem.AutoSave();
                    _daysForAutoSave = 0;
                }
                break;
            case 2:
                if (_daysForAutoSave >= 14)
                {
                    GameManager.Instance._saveSystem.AutoSave();
                    _daysForAutoSave = 0;
                }
                break;
            case 3:
                if (_mounthsForAutoSave >= 1)
                {
                    GameManager.Instance._saveSystem.AutoSave();
                    _mounthsForAutoSave = 0;
                }
                break;
            case 4:
                if (_mounthsForAutoSave >= 12)
                {
                    GameManager.Instance._saveSystem.AutoSave();
                    _mounthsForAutoSave = 0;
                }
                break;
            case 5:
                break;
        }
    }

    #endregion
}
