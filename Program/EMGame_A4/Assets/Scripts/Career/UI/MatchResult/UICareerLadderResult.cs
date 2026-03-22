using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerLadderResult : UICareerBase
{
    public const float MOVE_POS = -200;
    public const float TIME_SHOW = 1;
    public const float TIME_DELAY = 0.5f;

    public GameObject _moneyGO, _scoreGO, _rewardGO;
    public GameObject _scoreAdd, _scoreReduce;
    public Text _money, _score, _scoreChange, _reward;
    public UIScrollViewLayoutGroup _players;
    public RectTransform _contentRect;

    protected int _moneyGet;
    protected float _scoreInit, _scoreTarget, _scoreGet;
    protected List<float> _experienceGet, _expBuff;
    protected EMCharacter _commonCharacter;
    protected int _understandGet, _commonSkillGet, _specificBuff, _commonBuff;
    protected List<CfgCareerItem> _rewards;
    protected float _showDelay;

    void LateUpdate()
    {
        if(_scoreTarget > _scoreInit)
        {
            _scoreInit += _scoreGet / 2 * Time.deltaTime;
            if (_scoreInit > _scoreTarget)
                _scoreInit = _scoreTarget;

            _score.text = ((int)_scoreInit).ToString();
        }
        else if(_scoreTarget < _scoreInit)
        {
            _scoreInit -= _scoreGet / 2 * Time.deltaTime;
            if (_scoreInit > _scoreTarget)
                _scoreInit = _scoreTarget;

            _score.text = ((int)_scoreInit).ToString();
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        //*******************结算数据
        //金钱：0
        //天梯分：player._ladderBattleScore
        //经验：player._ladderBattleExp
        //理解：player._ladderBattleUnderstand

        _moneyGet = 0;
        _experienceGet = new List<float>();
        _expBuff = new List<float>();
        _rewards = new List<CfgCareerItem>();

        foreach (var player in GameManager.Instance._careerGame._playerTeamMembers)
        {
            EMCareerRole role = null;
            if (player == 0)
                role = GameManager.Instance._careerGame._player;
            else
                role = GameManager.Instance._careerGame.GetNPC(player);

            if (null != role)
            {
                float exp = GameManager.Instance._careerGame._player._ladderBattleExp;
                _experienceGet.Add(exp);
                _expBuff.Add(role.GetBuff_Exp(exp));
            }
        }

        _understandGet = GameManager.Instance._careerGame._player._ladderBattleUnderstand;
        _specificBuff = (int)GameManager.Instance._careerGame._player.GetBuff_Understand(_understandGet);
        _commonSkillGet = 0;
        _commonBuff = 0;

        _scoreInit = GameManager.Instance._careerGame._player._ladderScore;
        _scoreGet = GameManager.Instance._careerGame._player._ladderBattleScore;
        _scoreTarget = _scoreInit + _scoreGet;
        int newScore = (int)(GameManager.Instance._careerGame._player._ladderScore + _scoreGet);
        List<int> goals = GameManager.Instance._careerGame.GetArrivedLadderGoal(newScore);
        foreach (var g in goals)
        {
            //if (!GameManager.Instance._careerGame._player._ladderRewardedGoalScores.Contains(goal._scoreRequire))
            CfgCareerLadderGoal goal = GameManager.Instance._careerGame._ladderGoalManager.GetLadderGoal(g);
            if(null != goal)
            {
                _rewards.AddRange(goal._rewards);
                //GameManager.Instance._careerGame._player._ladderRewardedGoalScores.Add(goal._scoreRequire);
            }
            GameManager.Instance._careerGame._player._ladderAvaliableGoalScores.Remove(g);
        }

        //GameManager.Instance._careerGame._player.LadderScoreChange(GameManager.Instance._careerGame._player._ladderBattleScore);

        //*******************结算数据

        if (_moneyGet > 0)
        {
            _moneyGO.SetActive(true);
            _money.text = _moneyGet.ToString();

            CanvasGroup moneyCanvas = _moneyGO.GetComponent<CanvasGroup>();
            moneyCanvas.alpha = 0;
            moneyCanvas.DOFade(1, TIME_SHOW);
            RectTransform moneyRect = _moneyGO.transform.GetChild(0).GetComponent<RectTransform>();
            moneyRect.anchoredPosition = new Vector2(0, MOVE_POS);
            moneyRect.DOAnchorPos(Vector2.zero, TIME_SHOW);

            _showDelay += TIME_DELAY;
        }
        else
        {
            _moneyGO.SetActive(false);
            _showDelay = 0;
        }

        _score.text = GameManager.Instance._careerGame._player._ladderScore.ToString();
        _scoreChange.text = (_scoreGet >= 0 ? "<color=#73D617>+" : "<color=#FF3333>") + _scoreGet + "</color>";
        Utility.SetActive(_scoreAdd, _scoreGet >= 0);
        Utility.SetActive(_scoreReduce, _scoreGet < 0);
        CanvasGroup scoreCanvas = _scoreGO.GetComponent<CanvasGroup>();
        scoreCanvas.alpha = 0;
        scoreCanvas.DOFade(1, TIME_SHOW).SetDelay(_showDelay);
        RectTransform scoreRect = _scoreGO.transform.GetChild(0).GetComponent<RectTransform>();
        scoreRect.anchoredPosition = new Vector2(0, MOVE_POS);
        scoreRect.DOAnchorPos(Vector2.zero, TIME_SHOW).SetDelay(_showDelay);

        _showDelay += TIME_DELAY;

        if (_rewards.Count > 0)
        {
            _rewardGO.SetActive(true);
            _reward.text = "";
            for (int i = 0; i < _rewards.Count; i++)
            {
                _reward.text += EMCareerActionManager.GetItemActionDesc(_rewards[i], true);
                if (i != _rewards.Count - 1)
                    _reward.text += _rewards.Count <= 4 ? "\n" : "    ";
            }

            CanvasGroup rewardCanvas = _rewardGO.GetComponent<CanvasGroup>();
            rewardCanvas.alpha = 0;
            rewardCanvas.DOFade(1, TIME_SHOW).SetDelay(_showDelay);
            RectTransform rewardRect = _rewardGO.transform.GetChild(0).GetComponent<RectTransform>();
            rewardRect.anchoredPosition = new Vector2(0, MOVE_POS);
            rewardRect.DOAnchorPos(Vector2.zero, TIME_SHOW).SetDelay(_showDelay);

            _showDelay += TIME_DELAY;
        }
        else
        {
            _rewardGO.SetActive(false);
        }

        EMCareerGameRender.Instance.Show();

        _players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPlayerItemUpdate), _experienceGet.Count);
        //_players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPlayerItemUpdate), 0);

        _contentRect.anchoredPosition = Vector2.zero;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        bool levelUp = false;

        for (int i = 0; i < _experienceGet.Count; i++)
        {
            if (GameManager.Instance._careerGame._playerTeamMembers[i] == 0)
            {
                levelUp = GameManager.Instance._careerGame._player.AddGameExp(_experienceGet[i] + _expBuff[i]);

                GameManager.Instance._careerGame._player.ChangeHeorUnderstand(GameManager.Instance._careerGame._player._mobaGameUseHero, _understandGet + _specificBuff);
                GameManager.Instance._careerGame._player.ChangeHeorUnderstand(_commonCharacter.ToString(), _commonSkillGet + _commonBuff);
            }
            else
            {
                GameManager.Instance._careerGame.GetNPC(GameManager.Instance._careerGame._playerTeamMembers[i]).AddGameExp(_experienceGet[i] + _expBuff[i]);
            }
        }

        GameManager.Instance._careerGame._player.LadderScoreChange(GameManager.Instance._careerGame._player._ladderBattleScore);

        GameManager.Instance._careerGame._player.MoneyChange(_moneyGet);

        foreach (var item in _rewards)
        {
            EMCareerActionManager.TakeAction(new CfgCareerAction() { _type = CareerActionType.GetItem, _item = item });
        }

        if (levelUp)
        {
            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.LEVELUP") });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenAllocatePoints });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = new Action(OnResultEnd) });

            UICareerDialogueCustom.Show(dialogData, null);
        }
        else
        {
            OnResultEnd();
        }
    }

    void OnResultEnd()
    {
        GameManager.Instance._careerGame._player.ResetLadderBattleData();

        if (GameManager.Instance._careerGame._player._staminaCurrent < GameManager.Instance._careerGame._playerManager._ladderBattleStamina ||
            GameManager.Instance._careerGame._player._stressCurrent + GameManager.Instance._careerGame._playerManager._ladderBattleStress > GameManager.Instance._careerGame._player._stressLimit)
        {
            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOGLADDER.END01") });
            dialogData.Add(new UICareerDialogueCustom.DialogData()
            {
                _type = UICareerDialogueCustom.DialogDataType.TakeAction,
                _action = () =>
                {
                    GameManager.Instance._careerGame.Continue();
                }
            });
            UICareerDialogueCustom.Show(dialogData, null);
        }
        else
        {
            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();

            string stressText = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSADD");
            stressText = string.Format(stressText, ((int)GameManager.Instance._careerGame._playerManager._ladderBattleStress).ToString());

            string staminaText = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAREDUCE");
            staminaText = string.Format(staminaText, GameManager.Instance._careerGame._playerManager._ladderBattleStamina.ToString());

            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = staminaText });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { EMCareerActionManager.ShowStaminaEffect(-GameManager.Instance._careerGame._playerManager._ladderBattleStamina); } });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = stressText });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { EMCareerActionManager.ShowStressEffect((int)GameManager.Instance._careerGame._playerManager._ladderBattleStress); } });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.END01") });
            dialogData.Add(new UICareerDialogueCustom.DialogData()
            {
                _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
                _choices = new List<string>() { XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.YES"), XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.NO") },
                _choiceEffect = new List<UICareerDialogueCustom.DialogAction>() {
                            new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                            {
                                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLadder, UIManager.CanvasType.top);
                            } } ,
                            new UICareerDialogueCustom.DialogAction() {  _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                            {
                                GameManager.Instance._careerGame.Continue();
                            } } }
            });

            UICareerDialogueCustom.Show(dialogData, null);
        }
    }

    bool OnPlayerItemUpdate(int index, GameObject item)
    {
        if (index >= _experienceGet.Count)
            return false;

        item.GetComponent<UICareerMatchResultItem>().Show(index, TIME_DELAY * index + _showDelay, _experienceGet[index] + _expBuff[index], _understandGet + _specificBuff, _commonCharacter, _commonSkillGet + _commonBuff);

        return true;
    }
}
