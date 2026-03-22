using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerMatchResult : UICareerBase
{
    public const float MOVE_POS = -200;
    public const float TIME_SHOW = 1;
    public const float TIME_DELAY = 0.5f;

    public GameObject _moneyGO, _rewardGO;
    public Text _money, _reward;
    public UIScrollViewLayoutGroup _players;
    public RectTransform _contentRect;

    protected Action _onMatchEnd;

    protected int _moneyGet;
    protected List<float> _experienceGet, _expBuff;
    protected EMCharacter _commonCharacter;
    protected int _understandGet, _commonSkillGet, _specificBuff, _commonBuff;
    protected float _showDelay;
    protected List<CfgCareerItem> _rewards;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length > 0)
            _onMatchEnd = (Action)argument[0];
        else
            _onMatchEnd = null;

        //*******************结算数据

        _experienceGet = new List<float>();
        _expBuff = new List<float>();
        _rewards = new List<CfgCareerItem>();

        EMMatch match = GameManager.Instance.GetCurrentMatch();
        bool win = match.Result.scroe[0] > match.Result.scroe[1];
        float a, b, c;
        if (match._isPractice)
        {
            a = win ? EMCareerPlayer.EXP_A_PRACTICE_WIN : EMCareerPlayer.EXP_A_PRACTICE_LOSE;
            b = win ? EMCareerPlayer.EXP_B_PRACTICE_WIN : EMCareerPlayer.EXP_B_PRACTICE_LOSE;
            c = win ? EMCareerPlayer.EXP_C_PRACTICE_WIN : EMCareerPlayer.EXP_C_PRACTICE_LOSE;

            _moneyGet = win ? EMCareerPlayer.MONEY_PRACTICE_WIN : EMCareerPlayer.MONEY_PRACTICE_LOSE;

            //判断是否是首胜
            if(win && null != GameManager.Instance._careerGame._rewardedTeams && !GameManager.Instance._careerGame._rewardedTeams.Contains((uint)match.Team2Id))
            {
                CfgCareerTeam cfgTeam = GameManager.Instance._careerGame._teamManager.GetTeam((uint)match.Team2Id);
                _rewards.AddRange(cfgTeam._rewards);
                GameManager.Instance._careerGame._rewardedTeams.Add((uint)match.Team2Id);
            }
        }
        else
        {
            a = win ? EMCareerPlayer.EXP_A_MATCH_WIN : EMCareerPlayer.EXP_A_MATCH_LOSE;
            b = win ? EMCareerPlayer.EXP_B_MATCH_WIN : EMCareerPlayer.EXP_B_MATCH_LOSE;
            c = win ? EMCareerPlayer.EXP_C_MATCH_WIN : EMCareerPlayer.EXP_C_MATCH_LOSE;

            _moneyGet = EMCareerPlayer.MONEY_MATCH;
        }

        //敌方经验产出
        float exp = 0;
        float level = 0;
        foreach (var member in match.Team2._data.members)
        {
            CfgCareerRole cfgOp = GameManager.Instance._careerGame._roleManager.GetRole((uint)-member);
            if (null != cfgOp)
            {
                level += cfgOp._level;
                //经验：赢 a*(lv-1)^b+c  
                exp += a * Mathf.Pow(b, cfgOp._level - 1) + c;
            }
        }
        level = level / 5;
        int expCount = 0;
        for (int i = 0; i < 5; i++)
        {
            uint item = GameManager.Instance._careerGame._playerTeamMembers[i];

            EMCareerRole role = null;
            if (item == 0)
                role = GameManager.Instance._careerGame._player;
            else
                role = GameManager.Instance._careerGame.GetNPC(item);

            if (null != role)
            {
                //小于对方平均等级+5的选手才有经验分
                if (role._level <= level + 5)
                    expCount++;
            }
        }

        for (int i = 0; i < 5; i++)
        {
            uint item = GameManager.Instance._careerGame._playerTeamMembers[i];

            EMCareerRole role = null;
            if (item == 0)
                role = GameManager.Instance._careerGame._player;
            else
                role = GameManager.Instance._careerGame.GetNPC(item);

            if (null != role)
            {
                //小于对方平均等级+5的选手才有经验分
                if (role._level <= level + 5)
                {
                    _experienceGet.Add(exp / expCount);
                    _expBuff.Add(role.GetBuff_Exp(exp / expCount));
                }
                else
                {
                    _experienceGet.Add(0);
                    _expBuff.Add(role.GetBuff_Exp(0));
                }
            }
        }

        EMCareerPlayer.GetUnderstandOutput( EMCareerPlayer.OutputType.Match, win, GameManager.Instance._careerGame._player._level, out _understandGet, out _commonSkillGet);

        _specificBuff = (int)GameManager.Instance._careerGame._player.GetBuff_Understand(_understandGet);

        if (_commonSkillGet > 0)
        {
            _commonBuff = (int)GameManager.Instance._careerGame._player.GetBuff_Understand(_commonSkillGet);

            uint hero = 0;
            if (uint.TryParse(GameManager.Instance._careerGame._player._mobaGameUseHero, out hero))
            {
                CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion(hero);
                if (null != cfg)
                {
                    _commonCharacter = cfg._role[Utility.Random(GameManager.Instance._random, 0, cfg._role.Count)]._role;
                }
            }
        }
        else
        {
            _commonBuff = 0;
        }
        //*******************结算数据

        _showDelay = 0;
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
        }

        if(_rewards.Count > 0)
        {
            _rewardGO.SetActive(true);
            _reward.text = "";
            for (int i = 0; i < _rewards.Count; i++)
            {
                _reward.text += EMCareerActionManager.GetItemActionDesc(_rewards[i], true);
                if (i != _rewards.Count - 1)
                    _reward.text += "\n";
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

        _players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPlayerItemUpdate), 5);

        _contentRect.anchoredPosition = Vector2.zero;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (null == GameManager.Instance._careerGame || null == GameManager.Instance._careerGame._player || null == GameManager.Instance._careerGame._playerTeamMembers)
            return;

        bool levelUp = false;

        for (int i = 0; i < 5; i++)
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
            if (null != _onMatchEnd)
                dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = new Action(_onMatchEnd) });

            UICareerDialogueCustom.Show(dialogData, null);
        }
        else
        {
            if (null != _onMatchEnd)
                _onMatchEnd();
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
